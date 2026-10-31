using UnityEngine;
using TMPro;
public class TimeRaceScripts : MonoBehaviour
{
    public float maxTime, time;
    public GameObject losePanel, winPanel;
    public TextMeshProUGUI TimeT;
    void Start()
    {
        
    }

    // Update is called once per frame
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

    void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.gameObject.name);
         if(other.CompareTag("Player") || other.CompareTag("Collider"))
        {
            Debug.Log("player");
            winPanel.SetActive(true);
        }
    }

   

}
