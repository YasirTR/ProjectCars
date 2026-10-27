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
    for (int i = 5; i < 8; i++)
    {
      SlotCardScript slot = slots[i];

      if (slot.isCar)
      {
        if (slot.name == "Motor")
        {
          slot.part = slot.stat.maxSpeedPot;
          slot.pot = slot.stat.maxSpeed;
        }
        if (slot.name == "Gearbox")
        {
          slot.part = slot.stat.torquePot;
          slot.pot = slot.stat.torque;
        }
        if (slot.name == "Body")
        {
          slot.part = slot.stat.healthPot;
          slot.pot = slot.stat.healthPot.pot;
        }
        if (slot.name == "Tire")
        {
          slot.part = slot.stat.gripPot;
          slot.pot = slot.stat.grip;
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
