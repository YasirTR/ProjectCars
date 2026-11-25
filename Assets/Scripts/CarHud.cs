using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CarHud : MonoBehaviour
{
    public TextMeshProUGUI KmT, gasT,MoneyT;
    public Image GasImage;
    public Image[] healthImages;
    public Gradient gradient;
    AdsManager adsManager;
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
            // Henüz gövde parçası atanmamış araçlar da garajdan seçilebilir.
            float durability = stat.healthPot != null && stat.healthPot.pot > 0
                ? Mathf.Clamp01(stat.health[i] / stat.healthPot.pot)
                : 0f;
            healthImages[i].color = gradient.Evaluate(durability);
            healthImages[i].color = new Color(healthImages[i].color.r, healthImages[i].color.g, healthImages[i].color.b, (0.75f));
        }
    }
    public void updateKMH(float km)
    {
           KmT.text = km.ToString("F0")+"Km/h";
    }

    public void UpdateGarageHud()
    {
        gasT.text = 50 +"/"+ (int)stat.Gas;
        GasImage.fillAmount = Mathf.Clamp01(stat.Gas / 50);
        MoneyT.text = GameManager.Instance.Gold.ToString();
    }
    public void updateHud()
    {

    }

    public void Ads(int ads)
    {
        if (adsManager == null)
        {
            adsManager = GameManager.Instance.GetComponent<AdsManager>();

        }
        if (adsManager == null) return;
        switch (ads)
        {
            case 0:
                adsManager.ShowRewarded(AddGas);

                break;
                
                 case 1:
                adsManager.ShowRewarded(AddGold);

                break;
            default:
                break;
        }
       
    }


    public void AddGas()
    {
        stat.Gas += 15;
        stat.Gas = Mathf.Clamp(stat.Gas,0, 50);
        UpdateGarageHud();
    }
    public void AddGold()
    {
        GameManager.Instance.Gold += 25;
        UpdateGarageHud();
    }
}
