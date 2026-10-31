using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class SlotCardScript : MonoBehaviour
{
    public Image image,bar;
    public Sprite sprite;
    public TextMeshProUGUI nameT, valueT,potT;
    public float value, max,pot;
    public Part part;
    public bool isCar;
    public Stats stat;
    MarketScript marketScript;
   
    void Awake()
    {
        marketScript = GetComponentInParent<MarketScript>();
         if (isCar)
        {

            if (name == "Motor")
            {
                part = stat.maxSpeedPot;
                pot = stat.maxSpeed;
            }
            if (name == "Gearbox")
            {
                part = stat.torquePot;
                pot = stat.torque;
            }
            if (name == "Body")
            {
                part = stat.healthPot;
                pot = stat.healthPot.pot;
            }
            if (name == "Tire")
            {
                part = stat.gripPot;
                pot = stat.grip;
            }

            max = part.pot;
        }
    }

    void OnEnable()
    {
        StartCoroutine(wait());



    }
    
    IEnumerator wait()
    {
        yield return new WaitForEndOfFrame();
         image.sprite = part.sprite;
        nameT.text = part.name;
        potT.text = "potential" + part.pot.ToString("F1");
        bar.fillAmount = pot / max;
        if (!isCar)
        {

            valueT.text = value.ToString();
        }

    }
   
    public void Click()
    {
        Stats CM = GameManager.Instance.car.stats;
        if (part.isBought)
        {
            if (part.motor)
            {
                CM.maxSpeedPot = part;
            }
            if (part.gearbox)
            {
                CM.torquePot = part;
            }
            if (part.body)
            {
                CM.healthPot = part;
            }
            if (part.tire)
            {
                CM.gripPot = part;
            }
            marketScript.updateCard();
        }
        else
        {
            if (GameManager.Instance.ChechGold(part.value))
            {
                if (part.motor)
                {
                    CM.maxSpeedPot = part;
                }
                if (part.gearbox)
                {
                    CM.torquePot = part;
                }
                if (part.body)
                {
                    CM.healthPot = part;
                }
                if (part.tire)
                {
                    CM.gripPot = part;
                }
                part.isBought = true;
                marketScript.updateCard();
            }
        }


        GameManager.Instance.car.stats.setStats();
        marketScript.updateCard();

    }
}
