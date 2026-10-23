using UnityEngine;

namespace CarsTrainer.TrafficRacer
{
    public sealed class EndlessRoad : MonoBehaviour
    {
        public TrafficRacerGame game;
        public Transform[] segments;
        [Min(20)] public float segmentLength = 60f;
        public void ResetRoad()
        {
            for (int i = 0; i < segments.Length; i++)
            {
                segments[i].position = Vector3.forward * ((i - 1) * segmentLength);
                segments[i].localScale = new Vector3(game.laneWidth / 3.5f, 1, segmentLength / 60f);
            }
        }
        void LateUpdate()
        {
            if (!game.IsRunning) return;
            foreach (var segment in segments)
                while (segment.position.z + segmentLength * 0.5f < game.player.Body.position.z - 80)
                    segment.position += Vector3.forward * (segmentLength * segments.Length);
        }
        public void Shift(float distance)
        {
            foreach (var segment in segments) segment.position -= Vector3.forward * distance;
        }
    }
}
