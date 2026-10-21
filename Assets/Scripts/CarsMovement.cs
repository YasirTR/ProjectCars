
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class CarMovement : MonoBehaviour
{
    [Header("Wheels")]
    public WheelCollider frontLeft;
    public WheelCollider frontRight;
    public WheelCollider rearLeft;
    public WheelCollider rearRight;

    [Header("Car Settings")]
    public float motorTorque = 1500f;
    public float brakeTorque = 3000f;
    public float maxSteerAngle = 30f;
    float accelerator;
    float steer;
    float brake;

    public void RightButton()
    {
        steer = -1;

    }
    public void steerReset()
    {
        steer = 0;
    }
    public void LeftButton()
    {
        steer = 1;
    }
    public void acceleratorReset()
    {
        accelerator = 0;
    }
    public void ForwardButton()
    {
        accelerator = -1;
    }
    public void BrakeButton()
    {
        accelerator = 1;

    }


    #region kontroller 2

  [Header("Input")]
    public InputActionReference throttleAction;
    public InputActionReference steerAction;
    public InputActionReference brakeAction;

    private void OnEnable()
    {
        throttleAction.action.Enable();
        steerAction.action.Enable();
        brakeAction.action.Enable();
    }

    private void OnDisable()
    {
        throttleAction.action.Disable();
        steerAction.action.Disable();
        brakeAction.action.Disable();
    }

    #endregion

    private void FixedUpdate()
    {
        accelerator = throttleAction.action.ReadValue<float>();
        steer = steerAction.action.ReadValue<float>();
        brake = brakeAction.action.ReadValue<float>();
       
        if (brake > 0)
        {
            accelerator = -.5f;
            if(rearLeft.motorTorque<=0)
            {
                brake = 0;
            }
        }
        if(accelerator==0)
        {
            brake = 0.2f;
        }
        rearLeft.motorTorque = accelerator * motorTorque;
        rearRight.motorTorque = accelerator * motorTorque;

        // Ön tekerleklerle dönüş
        frontLeft.steerAngle = steer * maxSteerAngle;
        frontRight.steerAngle = steer * maxSteerAngle;

        // Dört tekerleğe fren
        float braking = brake * brakeTorque;

        frontLeft.brakeTorque = braking;
        frontRight.brakeTorque = braking;
        rearLeft.brakeTorque = braking;
        rearRight.brakeTorque = braking;
    }
}
