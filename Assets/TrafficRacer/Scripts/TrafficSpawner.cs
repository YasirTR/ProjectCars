using System.Collections.Generic;
using UnityEngine;

namespace CarsTrainer.TrafficRacer
{
    [DefaultExecutionOrder(-20)]
    public sealed class TrafficSpawner : MonoBehaviour
    {
        public TrafficRacerGame game;
        public TrafficVehicle vehiclePrefab;
        public Material[] vehicleColors;
        [Header("Traffic")]
        [Range(0.25f, 2f)] public float density = 1f;
        [Min(1)] public float trafficSpeed = 20f;
        [Min(80)] public float spawnAhead = 260f;
        [Min(20)] public float despawnBehind = 45f;
        [Min(30)] public float rowSpacing = 72f;
        [Min(4)] public int poolSize = 24;
        [Tooltip("Additional reaction time between groups, after allowing a full road crossing.")]
        [Min(0.5f)] public float reactionTime = 0.8f;

        public IReadOnlyList<TrafficVehicle> Vehicles => pool;
        public int TotalSpawned { get; private set; }
        public float EffectiveSpacing => Mathf.Max(rowSpacing / Mathf.Max(0.25f, density),
            Mathf.Max(0, game.player.maximumSpeed - runSpeed) *
            (game.laneWidth * 3f / Mathf.Max(1, game.player.lateralSpeed) + reactionTime +
             game.player.lateralSpeed / Mathf.Max(1, game.player.lateralAcceleration)) + 8f);
        readonly List<TrafficVehicle> pool = new List<TrafficVehicle>();
        float runSpeed;

        public void ResetTraffic()
        {
            // A common speed preserves group spacing forever: no catching up or merging into walls.
            runSpeed = Mathf.Clamp(trafficSpeed, 1, Mathf.Max(1, game.player.maximumSpeed - 5));
            while (pool.Count < poolSize)
            {
                var vehicle = Instantiate(vehiclePrefab, transform);
                vehicle.gameObject.SetActive(false);
                pool.Add(vehicle);
            }
            foreach (var vehicle in pool) vehicle.gameObject.SetActive(false);
            TotalSpawned = 0;
            for (float z = 80f; z <= spawnAhead; z += EffectiveSpacing) SpawnRow(z);
        }

        void FixedUpdate()
        {
            if (!game.IsRunning) return;
            float playerZ = game.player.Body.position.z;
            float farthest = playerZ;
            foreach (var vehicle in pool)
            {
                if (!vehicle.gameObject.activeSelf) continue;
                float relativeZ = vehicle.Position.z - playerZ;
                // Also reclaim distant cars when the player brakes to a standstill.
                if (relativeZ < -despawnBehind || relativeZ > spawnAhead + EffectiveSpacing * 2)
                { vehicle.gameObject.SetActive(false); continue; }
                vehicle.Advance(Time.fixedDeltaTime);
                farthest = Mathf.Max(farthest, vehicle.Position.z);
            }
            if (farthest < playerZ + spawnAhead)
                SpawnRow(Mathf.Max(playerZ + spawnAhead, farthest + EffectiveSpacing));
        }

        void SpawnRow(float z)
        {
            // At most two of the four lanes are occupied in each separated group.
            int first = Random.Range(0, 4);
            int second = (first + Random.Range(1, 4)) % 4;
            SpawnVehicle(first, z);
            if (Random.value < Mathf.Clamp01(density * 0.75f)) SpawnVehicle(second, z);
        }

        void SpawnVehicle(int lane, float z)
        {
            foreach (var vehicle in pool)
            {
                if (vehicle.gameObject.activeSelf) continue;
                vehicle.Spawn(lane, game.laneWidth, z, runSpeed, vehicleColors[Random.Range(0, vehicleColors.Length)]);
                TotalSpawned++;
                return;
            }
        }

        public void Shift(float distance)
        {
            foreach (var vehicle in pool)
                if (vehicle.gameObject.activeSelf) vehicle.Shift(distance);
        }
    }
}
