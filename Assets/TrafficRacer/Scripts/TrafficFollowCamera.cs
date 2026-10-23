using UnityEngine;

namespace CarsTrainer.TrafficRacer
{
    public sealed class TrafficFollowCamera : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0, 6.5f, -11f);
        [Range(0, 1)] public float lateralFollow = 0.45f;
        [Min(0.01f)] public float smoothTime = 0.16f;
        Vector3 velocity;
        Vector3 Desired => new Vector3(target.position.x * lateralFollow, target.position.y, target.position.z) + offset;
        void LateUpdate()
        {
            transform.position = Vector3.SmoothDamp(transform.position, Desired, ref velocity, smoothTime);
            transform.rotation = Quaternion.Euler(18, 0, 0);
        }
        public void Snap() { velocity = Vector3.zero; transform.position = Desired; transform.rotation = Quaternion.Euler(18, 0, 0); }
        public void Shift(float distance) => transform.position -= Vector3.forward * distance;
    }
}
