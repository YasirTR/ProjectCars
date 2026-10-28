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
        }
    }
    public void updateKMH(float km)
    {
           KmT.text = km.ToString("F0");
    }

    public void UpdateGarageHud()
    {
        gasT.text = (stat.Gas / 50).ToString();
        GasImage.fillAmount = Mathf.Clamp01(stat.Gas / 50);
        
    }
    public void updateHud()
    {
        
    }
}
