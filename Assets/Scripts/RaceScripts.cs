using UnityEngine;
using TMPro;
public class RaceScripts : MonoBehaviour
{
    public float maxTime, time;
    public GameObject losePanel, winPanel,OtherObj;
    public TextMeshProUGUI TimeT;
    public  int place,Turn,numberOfRAcer,th;
    public bool isOneTurn,isTime;
    public Zigzag zig;
    public Stats stats;
    public RaceRanking ranking;
    private int finishPosition;
    private bool rankingFinishHandled;
    public LoseWinScripts lose,win;
    void Start()
    {
        int a = place;
        place = numberOfRAcer * Turn;
        place += a;
        if(!isTime)
        {
            TimeT.transform.parent.gameObject.SetActive(false);
        }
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
        if (ranking != null)
        {
            int position = ranking.RegisterFinish(other.transform);
            if (position == 0) return;
            if (!other.CompareTag("Player") && !other.CompareTag("Collider")) return;
            if (rankingFinishHandled) return;
            rankingFinishHandled = true;
            finishPosition = position;
            numberOfRAcer = ranking.RacerCount;
            place = numberOfRAcer - position;
        }
        if (other.CompareTag("Player") || other.CompareTag("Collider"))
        {

            if (isOneTurn)
            {

                if (place > 0)
                {
                    winPanel.SetActive(true);
                    if (zig != null)
                    {
                        float t = maxTime - time;
                        zig.inTime(t);
                        GetComponent<BoxCollider>().enabled = false;
                        win.placeText.text = "+1 Grip";

                    }
                    else
                    {
                        float t = maxTime - time;
                        int a = 0;

                        if (t >= 50f)
                        {
                            a = 3;
                        }
                        else if (t >= 25)
                        {
                            a = 2;
                        }
                        else
                        {
                            a = 1;
                        }
                        stats.AddPot("Speed", a);
                        GetComponent<BoxCollider>().enabled = false;
                        win.placeText.text = "Your place:" + (ranking != null ? finishPosition + "/" + numberOfRAcer : (numberOfRAcer - place) + "th") + " \n +1 Max Speed";
                    }
                    Time.timeScale = 0.1f;

                }
                else
                {
                    losePanel.SetActive(true);
                    lose.placeText.text = "Your place:" + (ranking != null ? finishPosition + "/" + numberOfRAcer : (numberOfRAcer - place) + "th");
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
                            int a = 0;
                            int b = th - place;
                            if (b == 2)
                            {
                                a = 1;
                            }
                            else if (b == 1)
                            {
                                a = 2;
                            }
                            else if(b==0)
                            {
                                a = 3;
                            }
                           
                            zig.addPoint(a);
                            GetComponent<BoxCollider>().enabled = false;
                            win.placeText.text = "+1 Grip";
                        }
                        else
                        {
                             int a = 0;
                            int b = place - th;
                            if (b == 2) 
                            {
                                a = 1;
                            }
                            else if (b == 1)
                            {
                                a = 2;
                            }
                            else if(b==0)
                            {
                                a = 3;
                            }
                            stats.AddPot("MaxSpeed", a);
                            GetComponent<BoxCollider>().enabled = false;
                            win.placeText.text = "Your place:" + (ranking != null ? finishPosition + "/" + numberOfRAcer : (numberOfRAcer - place) + "th") + "\n +1 Max Speed";

                        }
                        Time.timeScale = 0.1f;
                    }
                    else
                    {
                        losePanel.SetActive(true);
                        lose.placeText.text = "Your place:" + (ranking != null ? finishPosition + "/" + numberOfRAcer : (numberOfRAcer - place) + "th");
                        Time.timeScale = 0.1f;
                    }
                }

            }
            
           stats.save();
        }
        if(other.CompareTag("oppement"))
        {
            place--;
        }
    }

   

}
