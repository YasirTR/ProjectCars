using TMPro;
using UnityEngine;

/// <summary>Ranks racers along an ordered, closed route, including signed lap progress.</summary>
public class RaceRanking : MonoBehaviour
{
    [SerializeField] private Transform[] route;
    [SerializeField] private Transform[] racers;
    [SerializeField] private TextMeshProUGUI rankingText;

    private Vector3[] points;
    private float[] lengths;
    private float[] distances;
    private float trackLength;
    private int[] segments;
    private int[] laps;
    private float[] progress;
    private int[] positions;
    private int[] finishPositions;
    private int finishedCount;
    private bool initialized;

    public int RacerCount => racers == null ? 0 : racers.Length;

    private void Start()
    {
        ResetRanking();
    }

    public void ResetRanking()
    {
        initialized = false;
        if (route == null || route.Length < 3 || racers == null || racers.Length < 2)
            return;

        points = new Vector3[route.Length];
        lengths = new float[route.Length];
        distances = new float[route.Length];
        trackLength = 0f;
        for (int i = 0; i < route.Length; i++)
        {
            if (route[i] == null || route[(i + 1) % route.Length] == null)
                return;
            points[i] = Flatten(route[i].position);
            distances[i] = trackLength;
            lengths[i] = Vector3.Distance(points[i], Flatten(route[(i + 1) % route.Length].position));
            if (lengths[i] < 0.01f)
                return;
            trackLength += lengths[i];
        }

        segments = new int[racers.Length];
        laps = new int[racers.Length];
        progress = new float[racers.Length];
        positions = new int[racers.Length];
        finishPositions = new int[racers.Length];
        finishedCount = 0;
        for (int i = 0; i < racers.Length; i++)
        {
            if (racers[i] == null)
                return;
            Vector3 position = Flatten(racers[i].position);
            int best = 0;
            float bestDistance = float.PositiveInfinity;
            for (int j = 0; j < points.Length; j++)
            {
                float distance = DistanceToSegment(position, j, out _);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = j;
                }
            }
            segments[i] = best;
            // The closing segment is immediately BEFORE the start, not a lap ahead.
            laps[i] = best == points.Length - 1 ? -1 : 0;
        }
        initialized = true;
        RefreshRanking();
    }

    private void LateUpdate()
    {
        RefreshRanking();
    }

    public void RefreshRanking()
    {
        if (!initialized)
            return;

        for (int i = 0; i < racers.Length; i++)
        {
            if (finishPositions[i] != 0 || racers[i] == null)
                continue;
            Vector3 position = Flatten(racers[i].position);
            int current = segments[i];
            int next = (current + 1) % points.Length;
            int previous = (current + points.Length - 1) % points.Length;
            float distance = DistanceToSegment(position, current, out float fraction);
            float nextDistance = DistanceToSegment(position, next, out float nextFraction);
            float previousDistance = DistanceToSegment(position, previous, out float previousFraction);
            if (nextDistance + 0.001f < distance && nextDistance <= previousDistance)
            {
                if (next == 0) laps[i]++;
                current = next;
                fraction = nextFraction;
            }
            else if (previousDistance + 0.001f < distance)
            {
                if (current == 0) laps[i]--;
                current = previous;
                fraction = previousFraction;
            }
            segments[i] = current;
            progress[i] = laps[i] * trackLength + distances[current] + fraction * lengths[current];
        }

        bool changed = false;
        for (int i = 0; i < racers.Length; i++)
        {
            int rank = finishPositions[i];
            if (rank == 0)
            {
                rank = finishedCount + 1;
                for (int j = 0; j < racers.Length; j++)
                {
                    if (j == i || finishPositions[j] != 0) continue;
                    if (progress[j] > progress[i] || (progress[j] == progress[i] && j < i)) rank++;
                }
            }
            changed |= positions[i] != rank;
            positions[i] = rank;
        }
        if (changed && rankingText != null)
        {
            rankingText.text = string.Empty;
            for (int rank = 1; rank <= racers.Length; rank++)
                for (int i = 0; i < racers.Length; i++)
                    if (positions[i] == rank)
                        rankingText.text += (rank == 1 ? "" : "\n") + rank + ". " + racers[i].name;
        }
    }

    public int GetPosition(Transform racer)
    {
        int index = FindRacer(racer);
        return initialized && index >= 0 ? positions[index] : 0;
    }

    public int RegisterFinish(Transform racer)
    {
        int index = FindRacer(racer);
        if (!initialized || index < 0) return 0;
        if (finishPositions[index] == 0)
            finishPositions[index] = ++finishedCount;
        RefreshRanking();
        return finishPositions[index];
    }

    private int FindRacer(Transform racer)
    {
        if (racers == null || racer == null) return -1;
        for (int i = 0; i < racers.Length; i++)
            if (racers[i] != null && (racer == racers[i] || racer.IsChildOf(racers[i]))) return i;
        return -1;
    }

    private float DistanceToSegment(Vector3 position, int segment, out float fraction)
    {
        Vector3 direction = points[(segment + 1) % points.Length] - points[segment];
        fraction = Mathf.Clamp01(Vector3.Dot(position - points[segment], direction) / direction.sqrMagnitude);
        return (position - (points[segment] + direction * fraction)).sqrMagnitude;
    }

    private static Vector3 Flatten(Vector3 position)
    {
        position.y = 0f;
        return position;
    }
}
