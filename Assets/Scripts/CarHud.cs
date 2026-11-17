using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CarHud : MonoBehaviour
{
    public TextMeshProUGUI KmT, gasT;
    public Image GasImage;
    public Image[] healthImages;
    public Gradient gradient;

    public Stats stat;
    void Start()
    {
        updateRaceHud();
        UpdateGarageHud();
    }

    // Update is called once per frame
    void Update()
    {
      
    }

    public void updateRaceHud()
    {
     
        for (int i = 0; i < healthImages.Length; i++)
        {
            healthImages[i].color = gradient.Evaluate(Mathf.Clamp01(stat.health[i] / stat.healthPot.pot));
            healthImages[i].color = new Color(healthImages[i].color.r, healthImages[i].color.g, healthImages[i].color.b, (0.75f));
        }
    }
    public void updateKMH(float km)
    {
           KmT.text = km.ToString("F0")+"Km/h";
    }

    public void UpdateGarageHud()
    {
        gasT.text = (50 +"/"+ stat.Gas).ToString();
        GasImage.fillAmount = Mathf.Clamp01(stat.Gas / 50);
        
    }
    public void updateHud()
    {
        
    }
}
