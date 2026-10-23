using UnityEngine;
using UnityEngine.InputSystem;

namespace CarsTrainer.TrafficRacer
{
    [RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
    public sealed class ArcadePlayerController : MonoBehaviour
    {
        [Header("References")]
        public TrafficRacerGame game;
        public Transform visual;
        public TouchDrivingControls touchControls;
        [Header("Speed (metres / second)")]
        [Min(0)] public float startingSpeed = 30f;
        [Min(1)] public float maximumSpeed = 50f;
        [Min(0.1f)] public float acceleration = 10f;
        [Min(0.1f)] public float braking = 22f;
        [Min(0)] public float coastDeceleration = 1f;
        [Header("Steering")]
        [Min(1)] public float lateralSpeed = 7f;
        [Min(1)] public float lateralAcceleration = 25f;
        [Min(0)] public float visualLean = 7f;

        public float Speed { get; private set; }
        public float MaximumX => game.laneWidth * 2f - box.size.x * 0.5f - 0.15f;
        public Rigidbody Body { get; private set; }
        BoxCollider box;
        float steering, throttle, brake, lateralVelocity;
        readonly RaycastHit[] hits = new RaycastHit[16];

        void Awake()
        {
            Body = GetComponent<Rigidbody>();
            box = GetComponent<BoxCollider>();
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            steering = keyboard == null ? 0 :
                ((keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) ? 1 : 0) -
                ((keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) ? 1 : 0);
            throttle = keyboard != null && (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) ? 1 : 0;
            brake = keyboard != null && (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) ? 1 : 0;
            if (touchControls != null)
            {
                steering = Mathf.Clamp(steering + touchControls.Steering, -1, 1);
                if (touchControls.Throttle) throttle = 1;
                if (touchControls.Brake) brake = 1;
            }
        }

        void FixedUpdate()
        {
            if (!game.IsRunning) return;
            float dt = Time.fixedDeltaTime;
            Speed = Mathf.Clamp(Speed + (brake > 0 ? -braking : throttle > 0 ? acceleration : -coastDeceleration) * dt, 0, maximumSpeed);
            lateralVelocity = Mathf.MoveTowards(lateralVelocity, steering * lateralSpeed * Mathf.Clamp01(Speed / 5f), lateralAcceleration * dt);
            Vector3 next = Body.position + new Vector3(lateralVelocity, 0, Speed) * dt;
            next.x = Mathf.Clamp(next.x, -MaximumX, MaximumX);
            Vector3 delta = next - Body.position;
            // Swept collider query supplements triggers, including at unusually high configured speeds.
            int count = Physics.BoxCastNonAlloc(Body.position + box.center, box.size * 0.5f,
                delta.normalized, hits, Quaternion.identity, delta.magnitude, ~0, QueryTriggerInteraction.Collide);
            for (int i = 0; i < count; i++)
            {
                if (hits[i].collider.GetComponent<TrafficVehicle>() == null) continue;
                game.EndRun();
                return;
            }
            Body.MovePosition(next);
            if (visual != null)
                visual.localRotation = Quaternion.Slerp(visual.localRotation,
                    Quaternion.Euler(0, steering * visualLean, -steering * visualLean * 0.4f), 10f * dt);
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<TrafficVehicle>() != null) game.EndRun();
        }

        public void ResetVehicle()
        {
            Teleport(new Vector3(-game.laneWidth * 0.5f, 0.8f, 0));
            Speed = Mathf.Clamp(startingSpeed, 0, maximumSpeed);
            lateralVelocity = steering = throttle = brake = 0;
            if (touchControls != null) touchControls.ReleaseAll();
            if (visual != null) visual.localRotation = Quaternion.identity;
        }

        public void Teleport(Vector3 position)
        {
            // Rigidbody interpolation otherwise leaves Transform at the previous run's pose
            // until the next physics update. Road recycling and camera snapping run sooner.
            var interpolation = Body.interpolation;
            Body.interpolation = RigidbodyInterpolation.None;
            Body.position = position;
            Body.rotation = Quaternion.identity;
            transform.SetPositionAndRotation(position, Quaternion.identity);
            Body.interpolation = interpolation;
        }

        public void StopVehicle()
        {
            Speed = 0;
            lateralVelocity = steering = throttle = brake = 0;
            if (touchControls != null) touchControls.ReleaseAll();
        }
    }
}
