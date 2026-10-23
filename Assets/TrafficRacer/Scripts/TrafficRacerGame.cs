using UnityEngine;
using UnityEngine.InputSystem;

namespace CarsTrainer.TrafficRacer
{
    [DefaultExecutionOrder(100)]
    public sealed class TrafficRacerGame : MonoBehaviour
    {
        [Min(3)] public float laneWidth = 3.5f;
        public TrafficPlayerVehicle player;
        public TrafficSpawner traffic;
        public EndlessRoad road;
        public TrafficFollowCamera followCamera;
        public TrafficRacerHud hud;
        public bool IsRunning { get; private set; }
        public double Distance => travelledOrigin + Mathf.Max(0, player.Body.position.z);
        double travelledOrigin;
        public bool isZigzag;

        void Start() => RestartRun();
        void Update()
        {
            if (!IsRunning && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame) RestartRun();
        }
        void FixedUpdate()
        {
            if (!IsRunning || player.Body.position.z < 2000f) return;
            const float shift = 1800f;
            travelledOrigin += shift;
            player.Teleport(player.Body.position - Vector3.forward * shift);
            traffic.Shift(shift);
            road.Shift(shift);
            followCamera.Shift(shift);
            Physics.SyncTransforms();
        }
        public void EndRun()
        {
            if (!IsRunning) return;
            IsRunning = false;
            player.StopVehicle();
            hud.ShowGameOver(true);
        }
        public void WonRun()
        {
            if (!IsRunning) return;
            IsRunning = false;
            player.StopVehicle();
            hud.ShowGameWon(true);
        }
        public void RestartRun()
        {
            IsRunning = false;
            travelledOrigin = 0;
            player.ResetVehicle();
            road.ResetRoad();
            traffic.ResetTraffic();
            Physics.SyncTransforms();
            followCamera.Snap();
            hud.ShowGameOver(false);
            IsRunning = true;
        }
    }
}
