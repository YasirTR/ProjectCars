using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;

public class StopAreaCar : MonoBehaviour
{
    public Rigidbody rb;
    public bool isActive;
    public float percent;
    public StopArea stop;
    public Stats stats;
    public LoseWinScripts lose, win;
    public TextMeshProUGUI distanceT;
    public GameObject area;

    void Start()
    {
        stats.torque = 1000;
        stats.maxSpeed = 200;
        rb.AddForce(Vector3.forward* stats.torque * 10000);

        area = stop.gameObject;
        StartCoroutine(start2());
    }
    IEnumerator start2()
    {
        yield return new WaitForSeconds(1);
        isActive = true;
        
    }
  
    
    // Update is called once per frame
    void Update()
    {
        check();
    }

    public bool check()
    {
        distanceT.text = Vector3.Distance(transform.position, area.transform.position).ToString("F1") +"M";
        if (isActive)
        {
            if (rb.linearVelocity.z < 0.1f)
            {
                percent = stop.GetOverlapPercent();
                isActive = false;

                
                if (percent >= 80)
                {
                    stats.AddPot("Grip", (int)(percent / 80));
                    win.gameObject.SetActive(true);
                    win.placeText.text = $"The car was within {percent.ToString("F1")}% of the area" + "\n Grip +1";
                }
                else
                {
                    lose.gameObject.SetActive(true);
                    lose.placeText.text = $"The car was within {percent}% of the area";
                }
                return true;
            }
        }


        return false;
    }
   
}
