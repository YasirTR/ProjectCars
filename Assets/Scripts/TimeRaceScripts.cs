using UnityEngine;
using TMPro;
public class TimeRaceScripts : MonoBehaviour
{
    public float maxTime, time;
    public GameObject losePanel, winPanel,OtherObj;
    public TextMeshProUGUI TimeT;
    public  int place,Turn;
    public bool isOneTurn;
    public Zigzag zig;
        public Stats stats;

    void Start()
    {
        
    }

    void Update()
    {

        if (time >= maxTime)
        {
            losePanel.SetActive(true);
            Time.timeScale = 0.1f;
        }
        else
        {
            time += Time.deltaTime;
            TimeT.text = time.ToString("F2") + "s /" + maxTime + "s";
        }
       
    }
    bool isFirst = false;
    void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.name);
        if (other.CompareTag("Player") || other.CompareTag("Collider"))
        {

            if (isOneTurn)
            {
              
                if (place > 0)
                {
                    winPanel.SetActive(true);
                    if (zig != null)
                    {
                        zig.inTime();
                        GetComponent<BoxCollider>().enabled = false;
                    }
                    else
                    {
                        stats.AddPot("Speed", 1);
                        GetComponent<BoxCollider>().enabled = false;

                    }
                    Time.timeScale = 0.1f;

                }
                else
                {
                     losePanel.SetActive(true);
                    Time.timeScale = 0.1f;
                }
            }
            else
            {
                OtherObj.SetActive(true);
                if (Turn <= 0)
                {
                    if (place > 0)
                    {
                        winPanel.SetActive(true);
                        if (zig != null)
                        {
                            zig.inTime();
                            GetComponent<BoxCollider>().enabled = false;

                        }
                        else
                        {
                            stats.AddPot("MaxSpeed", 1);
                            GetComponent<BoxCollider>().enabled = false;

                        }
                        Time.timeScale = 0.1f;
                    }
                    else
                    {
                        losePanel.SetActive(true);
                        Time.timeScale = 0.1f;
                    }
                }

            }
            
           
        }
        if(other.CompareTag("oppement"))
        {
            place--;
        }
    }

   

}
