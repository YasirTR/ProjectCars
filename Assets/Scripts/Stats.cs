using System;
using UnityEngine;

public class Stats : MonoBehaviour
{

    public float maxSpeed, torque, grip, turbo, Gas;
    public float[] health;
    public Part maxSpeedPot, torquePot, healthPot, gripPot, turboPot;

    public void setStats()
    {
        CarsMovement m = GetComponent<CarsMovement>();
        m.maxSteerAngle = Mathf.Min(gripPot.pot, grip);
        m.maxSpeed = Mathf.Min(maxSpeedPot.pot, maxSpeed);
        m.motorTorque = Mathf.Min(torquePot.pot, torque);
        health[0] = MathF.Min(healthPot.pot, health[0]);
        health[1] = MathF.Min(healthPot.pot, health[1]);
        health[2] = MathF.Min(healthPot.pot, health[2]);
        health[3] = MathF.Min(healthPot.pot, health[3]);
    }
    
    public void addHealth(int amount)
    {
        for (int i = 0; i < health.Length; i++)
        {
            health[i] += amount;
        }
        health[0] = MathF.Min(healthPot.pot, health[0]);
        health[1] = MathF.Min(healthPot.pot, health[1]);
        health[2] = MathF.Min(healthPot.pot, health[2]);
        health[3] = MathF.Min(healthPot.pot, health[3]);

    }
   public void save()
     {
       gameObject.GetComponent<Save>().SaveCar(this);
    }
    public void AddPot(string pot,int value)
    {
        switch (pot)
        {
            case "Speed":
                maxSpeed = Mathf.Min(maxSpeed + value, maxSpeedPot.pot);
                break;
            case "Torque":
                torque = Mathf.Min(torque + value, torquePot.pot);
                break;
            case "Grip":
                grip = Mathf.Min(grip + value, gripPot.pot);
                break;
                case "Health":
                healthPot.pot += value;
                break;
            default:
                break;
        }
        setStats();
    }
}
