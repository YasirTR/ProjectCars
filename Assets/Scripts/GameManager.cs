using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public  int Gold;
    public static GameManager Instance;
    public CarsMovement car;
    private void Awake()
    {

        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
      
        
    }

    public void WatchAd()
    {
        AdsManager.Instance.ShowRewarded(() =>
        {
            ChechGold(-50);
        });
    }

   

    public bool ChechGold(int Amount)
    {
        if (Amount >= Gold)
        {
            Gold -= Amount;
            return true;            
        }
        else
        {
            return false;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.spaceKey.isPressed)
        {
            if (AdsManager.Instance.IsInterstitialReady())
            {
                AdsManager.Instance.ShowInterstitial();
            }
            WatchAd();
        }
    }
}
