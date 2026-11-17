using UnityEngine;

public class Zigzag : MonoBehaviour
{
    public Stats stats;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    
    public void inTime()
    {
        stats.AddPot("Grip",1);
    }
}
