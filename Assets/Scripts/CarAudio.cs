using System;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[DisallowMultipleComponent]
public class CarAudio : MonoBehaviour
{
    [SerializeField] private AudioClip engineClip, crashClip;
    [SerializeField, Range(0f, 1f)] private float idleVolume = 0.08f;
    [SerializeField, Range(0f, 1f)] private float drivingVolume = 0.35f;
    [SerializeField, Range(0.1f, 3f)] private float minimumPitch = 0.85f;
    [SerializeField, Range(0.1f, 3f)] private float maximumPitch = 1.5f;
    [SerializeField, Range(0f, 0.3f)] private float throttlePitchBoost = 0.08f;
    [Tooltip("Time constant: 0.12 gives a nearly complete transition in about 0.36 seconds.")]
    [SerializeField, Min(0.01f)] private float smoothingTime = 0.12f;

    private AudioSource source;
    public AudioSource crashSource;
    private float speed, throttle;
    private bool engineRunning = true;
    private bool paused;

    // Any driving controller can supply these two normalized values.
    public void SetInput(float normalizedSpeed, float throttleInput)
    {
        speed = Mathf.Clamp01(normalizedSpeed);
        throttle = Mathf.Clamp01(throttleInput);
    }

    public void SetEngineRunning(bool running) => engineRunning = running;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.Stop();
        source.clip = engineClip;
        source.loop = true;
        source.spatialBlend = 0f;
        source.dopplerLevel = 0f;
        source.pitch = minimumPitch;
        source.volume = 0f;
        if (engineClip == null)
        {
            Debug.LogWarning("CarAudio: Assign an engine loop in the Inspector.", this);
            enabled = false;
        }
    }

    private void LateUpdate()
    {
        bool shouldPause = Time.timeScale <= 0f;
        if (shouldPause != paused)
        {
            paused = shouldPause;
            if (paused) source.Pause();
            else source.UnPause();
        }
        if (paused) return;

        float blend = 1f - Mathf.Exp(-Time.deltaTime / Mathf.Max(0.01f, smoothingTime));
        float targetPitch = Mathf.Clamp(Mathf.Lerp(minimumPitch, maximumPitch, speed)
            + throttle * throttlePitchBoost, 0.1f, 3f);
        float targetVolume = engineRunning
            ? Mathf.Lerp(idleVolume, drivingVolume, speed * 0.55f + throttle * 0.45f)
            : 0f;

        source.pitch = Mathf.Lerp(source.pitch, targetPitch, blend);
        source.volume = Mathf.Lerp(source.volume, targetVolume, blend);
        if (engineRunning && !source.isPlaying) source.Play();
        else if (!engineRunning && source.volume < 0.001f)
        {
            source.Stop();
            source.volume = 0f;
        }
    }

    private void OnDisable()
    {
        if (source != null)
        {
            source.Stop();
            source.volume = 0f;
        }
        paused = false;
    }
    
    public void PlayCrashSound()
    {
        crashSource.PlayOneShot(crashClip);
    }
}
