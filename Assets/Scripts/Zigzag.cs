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


    public void inTime(float time)
    {
        int a = 0;

        if (time >= 50f)
        {
            a = 3;
        }
        else if (time >= 25)
        {
            a = 2;
        }
        else
        {
            a = 1;
        }
     
    }
    public void addPoint(int a)
    {   stats.AddPot("Grip", a);
        
    }
}
