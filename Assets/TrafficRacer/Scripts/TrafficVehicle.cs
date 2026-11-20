using UnityEngine;

namespace CarsTrainer.TrafficRacer
{
    [RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
    public sealed class TrafficVehicle : MonoBehaviour
    {
        public int Lane { get; private set; }
        public float Speed { get; private set; }
        public Rigidbody Body { get; private set; }
        public Vector3 Position => Body.position;
        void Awake() => Body = GetComponent<Rigidbody>();

        public void Spawn(int lane, float laneWidth, float z, float speed, Material material)
        {
            Lane = lane;
            Speed = speed *Random.Range(0.5f, 1.2f);
            // Activate first: enabling a pooled Rigidbody restores its transform pose.
            gameObject.SetActive(true);
            Body.position = new Vector3((lane - 1.5f) * laneWidth, 0.85f, z);
            Body.rotation = Quaternion.identity;
            GetComponent<Renderer>().sharedMaterial = material;
        }

        public void Advance(float dt) => Body.MovePosition(Body.position + Vector3.forward * (Speed * dt));
        public void Shift(float distance) => Body.position -= Vector3.forward * distance;
    }
}
