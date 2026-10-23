using UnityEngine;

namespace CarsTrainer.TrafficRacer
{
    public sealed class TouchDrivingControls : MonoBehaviour
    {
        public TouchHoldButton left, right, throttle, brake;
        public float Steering => isActiveAndEnabled ? (right.IsPressed ? 1 : 0) - (left.IsPressed ? 1 : 0) : 0;
        public bool Throttle => isActiveAndEnabled && throttle.IsPressed;
        public bool Brake => isActiveAndEnabled && brake.IsPressed;

        public void ReleaseAll()
        {
            if (left != null) left.ReleaseAll();
            if (right != null) right.ReleaseAll();
            if (throttle != null) throttle.ReleaseAll();
            if (brake != null) brake.ReleaseAll();
        }
        void OnDisable() => ReleaseAll();
    }
}
