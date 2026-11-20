using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Splines;

/// <summary>
/// Builds two continuous, solid wall meshes along a spline. It creates one renderer and one
/// MeshCollider per side, so it does not create hundreds of wall GameObjects.
/// </summary>
[ExecuteAlways]
public class SplineWallGenerator : MonoBehaviour
{
    [Header("Spline")]
    [SerializeField] private SplineContainer splineContainer;
    [SerializeField, Min(0.25f)] private float sampleSpacing = 2f;
    [SerializeField] private bool rebuildWhenSplineChanges = true;

    [Header("Wall shape")]
    [Tooltip("Distance from the spline centre to each wall's centre.")]
    [SerializeField, Min(0f)] private float offset = 7.5f;
    [SerializeField, Min(0.05f)] private float height = 1.5f;
    [SerializeField, Min(0.02f)] private float thickness = 0.15f;
    [SerializeField] private float verticalOffset;

    [Header("Appearance and physics")]
    [SerializeField] private Material wallMaterial;
    [SerializeField] private PhysicsMaterial physicsMaterial;

    private const string LeftWallName = "Spline Wall Left";
    private const string RightWallName = "Spline Wall Right";

    private Mesh leftMesh;
    private Mesh rightMesh;

    private void Reset()
    {
        splineContainer = GetComponent<SplineContainer>();
    }

    private void OnEnable()
    {
        Spline.Changed += OnSplineChanged;
        Rebuild();
    }

    private void OnDisable()
    {
        Spline.Changed -= OnSplineChanged;
    }

    private void OnValidate()
    {
        Rebuild();
    }

    private void OnSplineChanged(Spline changedSpline, int knotIndex, SplineModification modification)
    {
        if (rebuildWhenSplineChanges && splineContainer != null && ContainsSpline(changedSpline))
            Rebuild();
    }

    private bool ContainsSpline(Spline spline)
    {
        foreach (Spline candidate in splineContainer.Splines)
        {
            if (candidate == spline)
                return true;
        }

        return false;
    }

    [ContextMenu("Rebuild Walls")]
    public void Rebuild()
    {
        if (splineContainer == null)
            splineContainer = GetComponent<SplineContainer>();

        if (splineContainer == null || splineContainer.Splines.Count == 0)
            return;

        Spline spline = splineContainer.Spline;
        if (spline == null || spline.Count < 2)
            return;

        int segmentCount = Mathf.Max(2, Mathf.CeilToInt(splineContainer.CalculateLength() / sampleSpacing));
        int pointCount = spline.Closed ? segmentCount : segmentCount + 1;

        BuildWall(GetOrCreateWall(LeftWallName, ref leftMesh), -1, pointCount, segmentCount, spline.Closed);
        BuildWall(GetOrCreateWall(RightWallName, ref rightMesh), 1, pointCount, segmentCount, spline.Closed);
    }

    private GameObject GetOrCreateWall(string wallName, ref Mesh mesh)
    {
        Transform wallTransform = transform.Find(wallName);
        GameObject wall;

        if (wallTransform == null)
        {
            wall = new GameObject(wallName, typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));
            wall.transform.SetParent(transform, false);
            wall.tag = "Wall";
        }
        else
        {
            wall = wallTransform.gameObject;
        }

        if (mesh == null)
        {
            mesh = new Mesh { name = wallName + " Mesh", indexFormat = IndexFormat.UInt32 };
            mesh.hideFlags = HideFlags.DontSave;
        }

        MeshRenderer renderer = wall.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = wallMaterial;

        MeshFilter filter = wall.GetComponent<MeshFilter>();
        filter.sharedMesh = mesh;

        MeshCollider collider = wall.GetComponent<MeshCollider>();
        collider.sharedMaterial = physicsMaterial;
        collider.sharedMesh = mesh;

        return wall;
    }

    private void BuildWall(GameObject wall, int side, int pointCount, int segmentCount, bool closed)
    {
        const int verticesPerPoint = 4;
        Vector3[] vertices = new Vector3[pointCount * verticesPerPoint];
        List<int> triangles = new List<int>(segmentCount * 24 + (closed ? 0 : 12));
        float halfThickness = thickness * 0.5f;

        for (int i = 0; i < pointCount; i++)
        {
            float t = i / (float)(closed ? pointCount : pointCount - 1);
            splineContainer.Evaluate(t, out float3 worldPosition, out float3 worldTangent, out float3 worldUp);

            Vector3 up = ((Vector3)worldUp).normalized;
            Vector3 tangent = ((Vector3)worldTangent).normalized;
            Vector3 right = Vector3.Cross(up, tangent).normalized;
            Vector3 bottom = (Vector3)worldPosition + right * (offset * side) + up * verticalOffset;
            Vector3 top = bottom + up * height;
            Vector3 depth = right * halfThickness;
            int vertex = i * verticesPerPoint;

            vertices[vertex] = transform.InverseTransformPoint(bottom - depth);
            vertices[vertex + 1] = transform.InverseTransformPoint(bottom + depth);
            vertices[vertex + 2] = transform.InverseTransformPoint(top - depth);
            vertices[vertex + 3] = transform.InverseTransformPoint(top + depth);
        }

        for (int i = 0; i < segmentCount; i++)
        {
            int next = (i + 1) % pointCount;
            AddQuad(triangles, i * verticesPerPoint, next * verticesPerPoint, 0, 2);
            AddQuadReversed(triangles, i * verticesPerPoint, next * verticesPerPoint, 1, 3);
            AddQuad(triangles, i * verticesPerPoint, next * verticesPerPoint, 2, 3);
            AddQuadReversed(triangles, i * verticesPerPoint, next * verticesPerPoint, 0, 1);
        }

        if (!closed)
        {
            AddEndCap(triangles, 0, false);
            AddEndCap(triangles, (pointCount - 1) * verticesPerPoint, true);
        }

        Mesh mesh = wall.GetComponent<MeshFilter>().sharedMesh;
        mesh.Clear();
        mesh.vertices = vertices;
        mesh.SetTriangles(triangles, 0, true);
        mesh.RecalculateBounds();
        mesh.RecalculateNormals();

        MeshCollider collider = wall.GetComponent<MeshCollider>();
        collider.sharedMesh = null;
        collider.sharedMesh = mesh;
    }

    private static void AddQuad(List<int> triangles, int current, int next, int a, int b)
    {
        triangles.Add(current + a);
        triangles.Add(next + a);
        triangles.Add(next + b);
        triangles.Add(current + a);
        triangles.Add(next + b);
        triangles.Add(current + b);
    }

    private static void AddQuadReversed(List<int> triangles, int current, int next, int a, int b)
    {
        triangles.Add(current + a);
        triangles.Add(current + b);
        triangles.Add(next + b);
        triangles.Add(current + a);
        triangles.Add(next + b);
        triangles.Add(next + a);
    }

    private static void AddEndCap(List<int> triangles, int vertex, bool reverse)
    {
        if (reverse)
        {
            triangles.Add(vertex);
            triangles.Add(vertex + 3);
            triangles.Add(vertex + 2);
            triangles.Add(vertex);
            triangles.Add(vertex + 1);
            triangles.Add(vertex + 3);
            return;
        }

        triangles.Add(vertex);
        triangles.Add(vertex + 2);
        triangles.Add(vertex + 3);
        triangles.Add(vertex);
        triangles.Add(vertex + 3);
        triangles.Add(vertex + 1);
    }

    private void OnDestroy()
    {
        DestroyMesh(leftMesh);
        DestroyMesh(rightMesh);
    }

    private static void DestroyMesh(Mesh mesh)
    {
        if (mesh == null)
            return;

        if (Application.isPlaying)
            Destroy(mesh);
        else
            DestroyImmediate(mesh);
    }
}
