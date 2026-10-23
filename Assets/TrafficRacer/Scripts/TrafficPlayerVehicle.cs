using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

namespace CarsTrainer.TrafficRacer
{
    // Input/lifecycle bridge only. CarMovement owns all driving forces and wheel steering.
    [DefaultExecutionOrder(-10)]
    [RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
    public sealed class TrafficPlayerVehicle : MonoBehaviour
    {
        public TrafficRacerGame game;
        public CarsMovement movement;
        public Stats stats;
        public TouchDrivingControls touchControls;
        public Rigidbody Body { get; private set; }
        public float Speed => Body == null ? 0 : Body.linearVelocity.magnitude;
        public float maximumSpeed => Mathf.Max(0, stats.maxSpeed) / 3.6f;
        void Awake() => Body = GetComponent<Rigidbody>();
        void FixedUpdate()
        {
            if (!game.IsRunning) return;
            var k = Keyboard.current;
            float throttle = k != null && (k.wKey.isPressed || k.upArrowKey.isPressed) ? 1 : 0;
            float brake = k != null && (k.sKey.isPressed || k.downArrowKey.isPressed) ? 1 : 0;
            float steer = k == null ? 0 : ((k.dKey.isPressed || k.rightArrowKey.isPressed) ? 1 : 0)
                - ((k.aKey.isPressed || k.leftArrowKey.isPressed) ? 1 : 0);
            if (touchControls != null)
            {
                if (touchControls.Throttle) throttle = 1;
                if (touchControls.Brake) brake = 1;
                steer = Mathf.Clamp(steer + touchControls.Steering, -1, 1);
            }
            movement.SetDriveInput(throttle, steer, brake);
        }
        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Finish"))
            {
                game.WonRun();
            }
            else if (other.CompareTag("Wall") || other.CompareTag("other"))
            {
                if (!isHit)
                {
                    stats.healt -= 5;
                    isHit = true;
                    StartCoroutine(hitCoolDown());
                }
                
            }

        }
        bool isHit;
        IEnumerator hitCoolDown()
        {
            yield return new WaitForSeconds(1);
            isHit = false;
        }
        void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.name == "Barrier") game.EndRun();
        }
        public void Teleport(Vector3 position)
        {
            var interpolation = Body.interpolation;
            Body.interpolation = RigidbodyInterpolation.None;
            Body.position = position;
            transform.position = position;
            Body.interpolation = interpolation;
        }
        public void ResetVehicle()
        {
            movement.enabled = false;
            Body.isKinematic = false;
            Body.linearVelocity = Body.angularVelocity = Vector3.zero;
            Body.rotation = Quaternion.identity;
            transform.rotation = Quaternion.identity;
            Teleport(new Vector3(-game.laneWidth * 0.5f, 0.85f, 0));
            movement.ClearDriveInput();
            if (touchControls != null) touchControls.ReleaseAll();
            movement.enabled = true;
        }
        public void StopVehicle()
        {
            movement.enabled = false;
            Body.linearVelocity = Body.angularVelocity = Vector3.zero;
            Body.isKinematic = true;
            if (touchControls != null) touchControls.ReleaseAll();
        }
    }
}
