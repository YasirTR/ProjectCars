
using System.Collections;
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

    public bool gamepad;

    [Header("Car Settings")]
    public float motorTorque = 1500f;
    public float maxSpeed;
    public float brakeTorque = 3000f;
    public float maxSteerAngle = 30f;
    float accelerator;
    float steer;
    float brake;

    [Header("Other")]
    public Stats stats;
    public Rigidbody rb;
    bool isHit;
    #region Buttons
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
        steer = 01;
    }
    public void acceleratorReset()
    {
        accelerator = 0;
    }
    public void ForwardButton()
    {
        accelerator = 1;
    }
    public void BrakeButton()
    {
        brake = 1;

    }

    #endregion
    #region kontroller 2

  [Header("Input")]
    public InputActionReference throttleAction;
    public InputActionReference steerAction;
    public InputActionReference brakeAction;
    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        stats=gameObject.GetComponent<Stats>();
    }
    
    private void OnEnable()
    {
        
        maxSteerAngle = stats.grip;
        maxSpeed = stats.maxSpeed;
        motorTorque = stats.torque;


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
        if (gamepad)
        {
            accelerator = throttleAction.action.ReadValue<float>();
            steer = steerAction.action.ReadValue<float>();
            brake = brakeAction.action.ReadValue<float>();
        }


        if (brake > 0)
        {
                     

            accelerator = -.5f;
            if (rearLeft.motorTorque <= 0)
            {
                brake = 0;

            }
            else
            {
                
            }
        }
        if (accelerator == 0)
        {
            rb.linearDamping = .2f;
        }
        else
        {
            rb.linearDamping = 0;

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
        Debug.Log("acc:" + accelerator + " Breke:" + brake+"Breke tork"+braking);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isHit)
        {
            if (collision.gameObject.CompareTag("Wall"))
            {
                stats.healt -= 5;
                isHit = true;
                StartCoroutine(hitCoolDown());
                
            }
        }
        
    }
    
    IEnumerator hitCoolDown()
    {
        yield return new WaitForSeconds(1);
        isHit = false;
    }
}
