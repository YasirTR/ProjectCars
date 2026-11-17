using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<GameManager>();
            }
            return _instance;
        }
    }
    public  int Gold;
    public CarsMovement car;
    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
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
        if (Amount < Gold)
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
        
    }
}
