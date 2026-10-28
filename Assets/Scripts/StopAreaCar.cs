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
    public GameObject Panel;
    public Stats stats;
    public TextMeshProUGUI scoreT;
    void Start()
    {
        rb.AddForce(Vector3.forward* stats.torque * 1000);

        StartCoroutine(start2());
    }
    IEnumerator start2()
    {
        yield return new WaitForSeconds(1);
        isActive = true;
        scoreT.text = $"The car was within {percent.ToString("F1")}% of the area" + "     Grip +1";
    }
  
    
    // Update is called once per frame
    void Update()
    {
        if (check())
        {
            Panel.SetActive(true);
        }
    }

    public bool check()
    {
        if (isActive)
        {
            Debug.Log(rb.linearVelocity.z < 0.1f);
            if (rb.linearVelocity.z < 0.1f)
            {
                percent = stop.GetOverlapPercent();
                isActive = false;

                scoreT.text = $"The car was within {percent}% of the area";
                if (percent >= 80)
                {
                    stats.grip += (int)(percent / 80);
                    scoreT.text = $"The car was within {percent.ToString("F1")}% of the area" + " Grip +1";
                }
                return true;
            }
        }


        return false;
    }
    public void Again()
    {
        SceneManager.LoadScene("Refleks pist");
    }

    public void GoBack()
    {
        SceneManager.LoadScene(1);
    }
}
