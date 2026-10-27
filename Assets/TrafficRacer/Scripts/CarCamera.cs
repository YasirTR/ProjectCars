using UnityEngine;

namespace CarsTrainer.TrafficRacer
{
    public class CarCamera : MonoBehaviour
    {
        public Transform target;
        public float distanceY, distanceZ, camFollowSpeed = 1f;
        Quaternion cameraRotation;
        void Start()
        {
        cameraRotation = target.rotation;
        }

        // Update is called once per frame
        void LateUpdate()
        {
            cameraRotation = Quaternion.Lerp(cameraRotation, target.rotation, Time.deltaTime * camFollowSpeed);

            Vector3 offset = new Vector3(0, distanceY, -distanceZ);

            transform.position = target.position + cameraRotation * offset;
            transform.LookAt(target.position);
        }
    }
}
