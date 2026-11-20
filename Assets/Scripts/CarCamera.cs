using System;
using UnityEngine;

using UnityEngine;

public class CarCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform target;
    [SerializeField] private Rigidbody targetRb;

    [Header("Position")]
    [SerializeField] private Vector3 offset = new Vector3(0, 3.5f, -7f);
    [SerializeField] private float positionSmooth = 8f;
    [SerializeField] private float rotationSmooth = 6f;

    [Header("Speed FOV")]
    [SerializeField] private Camera cam;
    [SerializeField] private float minFOV = 60f;
    [SerializeField] private float maxFOV = 75f;
    [SerializeField] private float maxSpeed = 160f;
    [SerializeField] private float fovSmooth = 3f;

    private void Awake()
    {
        if (cam == null)
            cam = GetComponent<Camera>();
    }

    private void Start()
    {
        SetTarget(GameObject.FindGameObjectWithTag("Player").transform);
    }

    private void LateUpdate()
    {
        if (target == null) return;

        FollowTarget();
        UpdateFOV();
    }

    private void FollowTarget()
    {
        // Aracın yönüne göre kamera pozisyonu
        Vector3 desiredPosition = target.position +
                                  target.rotation * offset;

        float posT = 1f - Mathf.Exp(-positionSmooth * Time.deltaTime);

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            posT
        );

        // Kameranın bakacağı nokta
        Vector3 lookPoint = target.position + Vector3.up * 1.2f;
        Vector3 direction = lookPoint - transform.position;

        if (direction.sqrMagnitude < 0.001f) return;

        Quaternion desiredRotation =
            Quaternion.LookRotation(direction, Vector3.up);

        float rotT = 1f - Mathf.Exp(-rotationSmooth * Time.deltaTime);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            desiredRotation,
            rotT
        );
    }

    private void UpdateFOV()
    {
        if (cam == null || targetRb == null) return;

        // m/s -> km/h
        float speed = targetRb.linearVelocity.magnitude * 3.6f;

        float t = Mathf.Clamp01(speed / Mathf.Max(1f, maxSpeed));
        float desiredFOV = Mathf.Lerp(minFOV, maxFOV, t);

        float smoothT = 1f - Mathf.Exp(-fovSmooth * Time.deltaTime);

        cam.fieldOfView = Mathf.Lerp(
            cam.fieldOfView,
            desiredFOV,
            smoothT
        );
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        targetRb = newTarget != null
            ? newTarget.GetComponent<Rigidbody>()
            : null;
    }
}
