using UnityEngine;
using System.Collections;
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
        public TrafficRacerHud hud;
        public bool IsRunning { get; private set; }
        public double Distance => travelledOrigin + Mathf.Max(0, player.Body.position.z);
        double travelledOrigin;
        public bool isZigzag;

        void Start() => StartCoroutine(waitStart());
        IEnumerator waitStart()
        {
            yield return new WaitForSeconds(0.1f);
            RestartRun();
        }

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
            Physics.SyncTransforms();
        }
         public struct PlayerDamagedEvent
    {
        public int DamageAmount;
        public int CurrentHealth;
    }
        private void OnEnable()
{
    EventBus.Subscribe<PlayerDamagedEvent>(EndRun);
}

private void OnDisable()
{
    // Obje kapandığında veya yok olduğunda abonelikten mutlaka çıkılmalı!
    EventBus.Unsubscribe<PlayerDamagedEvent>(EndRun);
}

        public void EndRun(PlayerDamagedEvent e)
        {
            if (!IsRunning) return;
            IsRunning = false;
            player.StopVehicle();
            hud.ShowGameOver(true);
        }
        public void WonRun()
        {
            Debug.Log("ğylğpığ");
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
            hud.ShowGameOver(false);
            IsRunning = true;
            Debug.Log(IsRunning);
        }
    }
}
