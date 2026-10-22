using UnityEngine;

public class Stats : MonoBehaviour
{

    public float maxSpeed, torque, healt, grip, turbo;
    public Part maxSpeedPot, torquePot, healtPot, gripPot, turboPot;
    
    public void setStats(CarsMovement m)
    {
        m.maxSteerAngle = grip;
        m.maxSpeed = maxSpeed;
        m.motorTorque = torque;
    }
}
