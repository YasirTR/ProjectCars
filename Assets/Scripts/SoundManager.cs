using System;
using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }
    public AudioMixer mixer;
    public AudioSource musicSource, menuSource;
    public AudioClip clickSound, music;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    private void Start()
    {
        musicSource.clip = music;
        musicSource.Play();
    }

    public void PlayClickSound()
    {
        menuSource.PlayOneShot(clickSound);
    }

    public void ChangeMasterVolume(float volume)
    {
        ChangeVolume("Master", volume);
    }
    
    public void ChangeSfxVolume(float volume)
    {
        ChangeVolume("SFX", volume);
    }

    public void ChangeMusicVolume(float volume)
    {
        ChangeVolume("Music", volume);
    }

    public void ChangeMenuVolume(float volume)
    {
        ChangeVolume("Menu", volume);
    }

    void ChangeVolume(string parameter, float value)
    {
        value = Mathf.Clamp01(value);

        float decibels = value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f;

        mixer.SetFloat(parameter, decibels);
    }
}
