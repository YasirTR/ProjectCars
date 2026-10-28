using UnityEngine;
using UnityEngine.InputSystem;

public class StopArea : MonoBehaviour
{
    public Collider objA, objB;
    public Vector3 probablityArea;

    void Start()
    {

        Vector3 pos = new Vector3(Random.Range(-probablityArea.x, probablityArea.x), probablityArea.y, Random.Range(-probablityArea.z, probablityArea.z));
        transform.position += pos;
    }
    
    public float GetOverlapPercent()
{
    Bounds a = objA.bounds;
    Bounds b = objB.bounds;

    float x = Mathf.Max(0,
        Mathf.Min(a.max.x, b.max.x) - Mathf.Max(a.min.x, b.min.x));

    float y = Mathf.Max(0,
        Mathf.Min(a.max.y, b.max.y) - Mathf.Max(a.min.y, b.min.y));

    float z = Mathf.Max(0,
        Mathf.Min(a.max.z, b.max.z) - Mathf.Max(a.min.z, b.min.z));

    float overlapVolume = x * y * z;
    float totalVolume = a.size.x * a.size.y * a.size.z;

    if (totalVolume <= 0) return 0;

    return overlapVolume / totalVolume * 100f;
}
    

}
