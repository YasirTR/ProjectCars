using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class CarCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform target;
    [SerializeField] private Rigidbody targetRb;

    [Header("Position")]
    [SerializeField] private Vector3 offset = new Vector3(0, 3.5f, -7f);
    [SerializeField] private float positionSmooth = 8f;
    [SerializeField] private float rotationSmooth = 6f;

    [Header("Touch Orbit")]
    [SerializeField] private float horizontalDragSensitivity = 0.2f;
    [SerializeField] private float verticalDragSensitivity = 0.12f;
    [SerializeField] private float minPitch = -20f;
    [SerializeField] private float maxPitch = 35f;
    [SerializeField] private float recenterDelay = 0.75f;
    [SerializeField] private float recenterSpeed = 5f;

    [Header("Speed FOV")]
    [SerializeField] private Camera cam;
    [SerializeField] private float minFOV = 60f;
    [SerializeField] private float maxFOV = 75f;
    [SerializeField] private float maxSpeed = 160f;
    [SerializeField] private float fovSmooth = 3f;

    private float orbitYaw;
    private float orbitPitch;
    private float lastDragTime;
    private bool isDragging;
    private Vector2 lastPointerPosition;
    private bool pointerWasPressed;
    private bool pointerStartedOverUi;
    private readonly List<RaycastResult> uiRaycastResults = new List<RaycastResult>();

    private void Awake()
    {
        if (cam == null)
            cam = GetComponent<Camera>();
    }

    private void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) SetTarget(player.transform);
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        UpdateTouchOrbit();
        FollowTarget();
        UpdateFOV();
    }

    private void UpdateTouchOrbit()
    {
        isDragging = false;
        Pointer pointer = Pointer.current;

        if (pointer != null && pointer.press.isPressed)
        {
            Vector2 pointerPosition = pointer.position.ReadValue();

            if (!pointerWasPressed)
            {
                lastPointerPosition = pointerPosition;
                pointerStartedOverUi = IsPointerOverUi(pointerPosition);
            }

            if (!pointerStartedOverUi)
            {
                Vector2 pointerDelta = pointerPosition - lastPointerPosition;

                if (pointerDelta.sqrMagnitude > 0f)
                {
                    ApplyOrbitDelta(pointerDelta);
                    isDragging = true;
                }

                lastDragTime = Time.time;
            }

            lastPointerPosition = pointerPosition;
            pointerWasPressed = true;
        }
        else
        {
            pointerWasPressed = false;
            pointerStartedOverUi = false;
        }

        if (!isDragging && Time.time >= lastDragTime + recenterDelay)
        {
            orbitYaw = Mathf.MoveTowards(orbitYaw, 0f, recenterSpeed * Time.deltaTime);
            orbitPitch = Mathf.MoveTowards(orbitPitch, 0f, recenterSpeed * Time.deltaTime);
        }
    }

    private bool IsPointerOverUi(Vector2 screenPosition)
    {
        if (EventSystem.current == null)
            return false;

        PointerEventData eventData = new PointerEventData(EventSystem.current)
        {
            position = screenPosition
        };

        uiRaycastResults.Clear();
        EventSystem.current.RaycastAll(eventData, uiRaycastResults);
        return uiRaycastResults.Count > 0;
    }

    private void ApplyOrbitDelta(Vector2 dragDelta)
    {
        orbitYaw += dragDelta.x * horizontalDragSensitivity;
        orbitPitch -= dragDelta.y * verticalDragSensitivity;
        orbitPitch = Mathf.Clamp(orbitPitch, minPitch, maxPitch);
    }

    private void FollowTarget()
    {
        // Aracın yönüne göre kamera pozisyonu
        Quaternion orbitRotation = Quaternion.Euler(orbitPitch, orbitYaw, 0f);
        Vector3 desiredPosition = target.position +
                                  target.rotation * orbitRotation * offset;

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

    // Menünün geçiş hedefi, sürüş kamerasının Inspector ayarlarını kullanır.
    public void GetDrivingPose(out Vector3 position, out Quaternion rotation, out float fieldOfView)
    {
        position = target != null ? target.position + target.rotation * offset : transform.position;
        Vector3 direction = target != null
            ? target.position + Vector3.up * 1.2f - position
            : transform.forward;
        rotation = Quaternion.LookRotation(direction, Vector3.up);
        fieldOfView = minFOV;
    }
}
