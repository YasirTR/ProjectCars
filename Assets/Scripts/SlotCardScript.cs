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
        if (part.motor)
        {
            GameManager.Instance.car.stats.maxSpeedPot = part;
        }
        if (part.gearbox)
        {
            GameManager.Instance.car.stats.torquePot = part;
        }
        if (part.body)
        {
            GameManager.Instance.car.stats.healtPot = part;
        }
        if(part.tire)
        {
            GameManager.Instance.car.stats.gripPot = part;
        }
    }
}
