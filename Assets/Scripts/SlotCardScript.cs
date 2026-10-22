using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SlotCardScript : MonoBehaviour
{
    public Image image,bar;
    public Sprite sprite;
    public TextMeshProUGUI nameT, valueT;
    public float value, max;
    public Part part;
    void Start()
    {

    }

    void OnEnable()
    {
        image.sprite = sprite;
        nameT.text = part.name;
        valueT.text =  "potential"+part.pot.ToString("F1");
        bar.fillAmount = value / max;
    }

    public void Click()
    {
        CarsMovement CM = GameManager.Instance.car;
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

        GameManager.Instance.car.stats.setStats(CM);
    }
}
