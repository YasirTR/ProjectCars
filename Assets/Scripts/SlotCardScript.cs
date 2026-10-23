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
        CarsMovement CM = GameManager.Instance.car;
        if (part.isBought)
        {
            if (part.motor)
            {
                CM.stats.maxSpeedPot = part;
            }
            if (part.gearbox)
            {
                CM.stats.torquePot = part;
            }
            if (part.body)
            {
                CM.stats.healtPot = part;
            }
            if (part.tire)
            {
                CM.stats.gripPot = part;
            }
        }
        else
        {
            if (GameManager.Instance.ChechGold(part.value))
            {
                if (part.motor)
                {
                    CM.stats.maxSpeedPot = part;
                }
                if (part.gearbox)
                {
                    CM.stats.torquePot = part;
                }
                if (part.body)
                {
                    CM.stats.healtPot = part;
                }
                if (part.tire)
                {
                    CM.stats.gripPot = part;
                }
                part.isBought = true;
            }
        }
       

        GameManager.Instance.car.stats.setStats(CM);
    }
}
