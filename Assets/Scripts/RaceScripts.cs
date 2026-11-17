using UnityEngine;
using TMPro;
public class RaceScripts : MonoBehaviour
{
    public float maxTime, time;
    public GameObject losePanel, winPanel,OtherObj;
    public TextMeshProUGUI TimeT;
    public  int place,Turn,numberOfRAcer;
    public bool isOneTurn,isTime;
    public Zigzag zig;
    public Stats stats;
    public LoseWinScripts lose,win;
    void Start()
    {
        int a = place;
        place = numberOfRAcer * Turn;
        place += a;
    }

    void Update()
    {
        if (isTime)
        {
            if (time >= maxTime)
            {
                losePanel.SetActive(true);
                lose.placeText.text = "You was not fast enough";
                Time.timeScale = 0.1f;
            }
            else
            {
                time += Time.deltaTime;
                TimeT.text = time.ToString("F2") + "s /" + maxTime + "s";
            }

        }
       
       
    }
    void OnTriggerEnter(Collider other)
    {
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
                        win.placeText.text = "+1 Grip";
                    }
                    else
                    {
                        stats.AddPot("Speed", 1);
                        GetComponent<BoxCollider>().enabled = false;
                        win.placeText.text = "Your place:" + (numberOfRAcer - place) + "th \n +1 Max Speed";
                    }
                    Time.timeScale = 0.1f;

                }
                else
                {
                    losePanel.SetActive(true);
                     lose.placeText.text = "Your place:" + (numberOfRAcer - place) + "th";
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
                            win.placeText.text = "+1 Grip";
                        }
                        else
                        {
                            stats.AddPot("MaxSpeed", 1);
                            GetComponent<BoxCollider>().enabled = false;
                            win.placeText.text = "Your place:" + (numberOfRAcer - place) + "th\n +1 Max Speed";

                        }
                        Time.timeScale = 0.1f;
                    }
                    else
                    {
                        losePanel.SetActive(true);
                        lose.placeText.text = "Your place:" + (numberOfRAcer - place) + "th";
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
