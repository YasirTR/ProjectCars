using UnityEngine;

public class Stats : MonoBehaviour
{

    public float maxSpeed, torque, healt, grip, turbo;
    public Part maxSpeedPot, torquePot, healtPot, gripPot, turboPot;
    
    public void setStats(CarsMovement m)
    {
        if (grip < gripPot.pot)
        {
            m.maxSteerAngle = grip;
        }
        else
        {
            m.maxSteerAngle = gripPot.pot;
        }
        if (maxSpeed < maxSpeedPot.pot)
        {
             m.maxSpeed = maxSpeed;
        }
        else
        {
             m.maxSpeed = maxSpeed;
        }
          if(torque<torquePot.pot)
        {
           m.motorTorque = torque;
        }
        else
        {
            m.motorTorque = torque;
        }
       
        
    }
}
