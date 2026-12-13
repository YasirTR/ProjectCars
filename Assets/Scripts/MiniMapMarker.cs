using UnityEngine;

public class MinimapMarker : MonoBehaviour
{
    public Transform player;
    public Transform target;
    float maxRadius = 80;
    Vector3 scale;
    public GameObject Map;

    void Start()
    {
        scale = transform.localScale;
        if(player!=null)
        {
            Map = player.GetComponent<CarsMovement>().everyWherePanel.transform.GetChild(0).gameObject;

        }

    }
    public void UpdateMap()
    {
        
    }
    void LateUpdate()
    {

        if (player != null)
        {
            if (Map == null)
            {
                Map = GameObject.Find("Map");
            }
            else
            {
                 transform.position = target.position;
                return;
            }
            if (!Map.activeSelf)
            {
                Vector3 dir = target.position - player.position;
                float distXZ = new Vector2(dir.x, dir.z).magnitude;
                float angleRad = Mathf.Atan2(dir.x, dir.z);

                bool isOutside = distXZ > maxRadius;
                float clampedDist = Mathf.Min(distXZ, maxRadius);

                float offsetX = Mathf.Sin(angleRad) * clampedDist;
                float offsetZ = Mathf.Cos(angleRad) * clampedDist;

                transform.position = new Vector3(
                    player.position.x + offsetX,
                    transform.position.y,
                    player.position.z + offsetZ
                );

                // Boyut (Scale) ayarı
                float targetScale = isOutside ? 0.75f : 1f;
                transform.localScale = Vector3.Lerp(transform.localScale, scale * targetScale, Time.deltaTime * 10f);

                // Alpha ayarı (2D SpriteRenderer örneği)
                SpriteRenderer sr = GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    Color c = sr.color;
                    c.a = isOutside ? 0.5f : 1f;
                    sr.color = c;
                }
            }
            else
            {
                transform.position = target.position;
                SpriteRenderer sr = GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    Color c = sr.color;
                    c.a = 1;
                    sr.color = c;
                }
            }
        }
        else
        {
            player = GameObject.FindWithTag("Player").gameObject.transform;
            Map = player.GetComponent<CarsMovement>().everyWherePanel.transform.GetChild(0).gameObject;
        }
       
       

    }
    
   
}