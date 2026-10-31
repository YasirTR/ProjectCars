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
    for (int i = 0; i < Amount; i++)
    {
      int r = Random.Range(0, 5);
      Debug.Log(r);
      switch (r)
      {
        case 0:
          slots[i].part = Resources.Load<Part>($"Motor/{"Motor " + Random.Range(1, 5)}");
          break;
        case 1:
          slots[i].part = Resources.Load<Part>($"Body/{"Body " + Random.Range(1, 5)}");
          break;
        case 2:
          slots[i].part = Resources.Load<Part>($"Gearbox/{"Gearbox " + Random.Range(1, 5)}");
          break;
        case 3:
          slots[i].part = Resources.Load<Part>($"Tire/{"Tire " + Random.Range(1, 5)}");
          break;
        case 4:
          slots[i].part = Resources.Load<Part>($"Nitro/{"Nitro " + Random.Range(1, 5)}");
          break;
        default:
          slots[i].part = Resources.Load<Part>($"Motor/{"Motor " + Random.Range(1, 5)}");
          break;
      }
    }

  }

  public void updateCard()
  {
    for (int i = 5; i < 9; i++)
    {
      SlotCardScript slot = slots[i];
      Debug.Log(slot.part);
      if (slot.isCar)
      {
        if (slot.name == "Motor")
        {
          slot.part = slot.stat.maxSpeedPot;
          slot.pot = slot.stat.maxSpeed;
          Debug.Log("motor");
        }
        if (slot.name == "Gearbox")
        {
          slot.part = slot.stat.torquePot;
          slot.pot = slot.stat.torque;
          Debug.Log("gearbox");
        }
        if (slot.name == "Body")
        {
          slot.part = slot.stat.healthPot;
          slot.pot = slot.stat.healthPot.pot;
          Debug.Log("body");
        }
        if (slot.name == "Tire")
        {
          slot.part = slot.stat.gripPot;
          slot.pot = slot.stat.grip;
          Debug.Log("tire");
        }

        slot.max = slot.part.pot;
      }
      else
      {
        slot.valueT.text = slot.value.ToString();
      }
      slot.image.sprite = slot.part.sprite;
      slot.nameT.text = slot.part.name;
      slot.potT.text = "potential" + slot.part.pot.ToString("F1");
      slot.bar.fillAmount = slot.pot / slot.max;

    }


  }
}
