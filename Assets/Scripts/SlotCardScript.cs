using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SlotCardScript : MonoBehaviour
{
    public Image image,bar;
    public Sprite sprite;
    public TextMeshProUGUI nameT, valueT,potT;
    public float value, max,pot;
    public Part part;
    void Start()
    {

    }

    void OnEnable()
    {
        image.sprite = sprite;
        nameT.text = part.name;
        valueT.text = value.ToString();
        bar.fillAmount = value / max;
        potT.text = "potential" + part.pot.ToString("F1");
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
            }
        }
       

        GameManager.Instance.car.stats.setStats();
    }
}
