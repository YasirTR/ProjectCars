using UnityEngine;

public class Stats : MonoBehaviour
{

    public float maxSpeed, torque, healt, grip, turbo;
    public Part maxSpeedPot, torquePot, healtPot, gripPot, turboPot;
    
    public void setStats(CarsMovement m)
    {
        m.maxSteerAngle = Mathf.Min(gripPot.pot, grip);
        m.maxSpeed = Mathf.Min(maxSpeedPot.pot, maxSpeed);
        m.motorTorque = Mathf.Min(torquePot.pot, torque);
                     
    }
}
