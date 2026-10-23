using UnityEngine;

public class MarketScript : MonoBehaviour
{
    public SlotCardScript[] slots;
    
    void Start()
    {
    }
    void OnEnable()
    {
                getRandomCard(5);

    }
    // Update is called once per frame
    void Update()
    {

    }
    
    public void getRandomCard(int Amount)
    {
        for(int i =0; i<Amount; i++)
        {
            int r = Random.Range(0, 5);
            Debug.Log(r);
            switch (r)
            {
                case 0:
                    slots[i].part = Resources.Load<Part>($"Motor/{"Motor "+ Random.Range(1,5)}");
                    break;
                case 1:
                  slots[i].part = Resources.Load<Part>($"Body/{"Body "+ Random.Range(1,5)}");
                    break;
                case 2:
                  slots[i].part = Resources.Load<Part>($"Gearbox/{"Gearbox "+ Random.Range(1,5)}");
                    break;
                case 3:
                  slots[i].part = Resources.Load<Part>($"Tire/{"Tire "+ Random.Range(1,5)}");
                    break;
                case 4:
                  slots[i].part = Resources.Load<Part>($"Nitro/{"Nitro "+ Random.Range(1,5)}");
                    break;
                default:
                  slots[i].part = Resources.Load<Part>($"Motor/{"Motor "+ Random.Range(1,5)}");
                    break;
            }
        }
        
    }
}
