
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CarsMovement : MonoBehaviour
{
    [Header("Wheels")]
    public WheelCollider frontLeft;
    public WheelCollider frontRight;
    public WheelCollider rearLeft;
    public WheelCollider rearRight;
    public Save save;
    public bool gamepad;
    public bool miniGameControls,minigame2;
    public int carNumber;

    [Header("Car Settings")]
    public float motorTorque = 1500f;
    public float maxSpeed;
    public float brakeTorque = 3000f;
    public float maxSteerAngle = 30f;
    public float accelerator;
    float steer;
    float brake;

    [Header("Other")]
    public Stats stats;
    public Rigidbody rb;
    bool isHit;
    public CarHud hud;
    public int damage;

    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        stats = gameObject.GetComponent<Stats>();
        stats = save.Loadcar(stats);
    }
    void Start()
    {
        GameManager.Instance.car = GetComponent<CarsMovement>();
    }
    #region Buttons
    public void RightButton()
    {
        steer = 1;

    }
    public void steerReset()
    {
        steer = 0;
    }
    public void LeftButton()
    {
        steer = -1;
    }
    public void acceleratorReset()
    {
        accelerator = 0;
        brake = 0;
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
   

    private void OnEnable()
    {
        
        stats.setStats();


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

    public void SetDriveInput(float throttle, float steering, float braking)
    {
        accelerator = Mathf.Clamp01(throttle);
        steer = Mathf.Clamp(steering, -1, 1);
        brake = Mathf.Clamp01(braking);
    }

    public void ClearDriveInput()
    {
        accelerator = steer = brake = 0;
        foreach (var wheel in new[] { frontLeft, frontRight, rearLeft, rearRight })
            if (wheel != null) { wheel.motorTorque = 0; wheel.brakeTorque = 0; wheel.steerAngle = 0; }
    }

    private void FixedUpdate()
    {

        if (miniGameControls)
        {
            motorTorque = Mathf.Max(0, stats.torque);
            maxSpeed = Mathf.Max(0, stats.maxSpeed); // km/h
            maxSteerAngle = Mathf.Clamp(stats.grip, 0, 45);
            float forwardSpeed = Vector3.Dot(rb.linearVelocity, transform.forward);
            float speedKmh = rb.linearVelocity.magnitude * 3.6f;
            float torque = brake > 0 || speedKmh >= maxSpeed ? 0 : accelerator * motorTorque;
            rearLeft.motorTorque = rearRight.motorTorque = torque;
            float angle = steer * maxSteerAngle / (1 + Mathf.Abs(forwardSpeed) * 0.18f);
            frontLeft.steerAngle = frontRight.steerAngle = angle;
            float stopping = brake * brakeTorque;
            if (forwardSpeed < -0.1f || speedKmh > maxSpeed + 1) stopping = Mathf.Max(stopping, brakeTorque);
            frontLeft.brakeTorque = frontRight.brakeTorque = rearLeft.brakeTorque = rearRight.brakeTorque = stopping;
            rb.linearDamping = accelerator > 0 ? 0.01f : 0.12f;
            hud.updateHud(speedKmh);
            return;
        }    
        else
        {
            if (gamepad)
            {
                accelerator = throttleAction.action.ReadValue<float>();
                steer = steerAction.action.ReadValue<float>();
                brake = brakeAction.action.ReadValue<float>();
            }
            motorTorque = Mathf.Max(0, stats.torque);
            maxSpeed = Mathf.Max(0, stats.maxSpeed);
            maxSteerAngle = Mathf.Clamp(stats.grip, 0, 45);

            float forwardSpeed = Vector3.Dot(rb.linearVelocity, transform.forward);
            float speedKmh = rb.linearVelocity.magnitude * 3.6f;

            float torque = 0;
            float stopping = 0;

            if (accelerator > 0)
            {
                if (forwardSpeed < -0.5f)
                    stopping = accelerator * brakeTorque;
                else if (speedKmh < maxSpeed)
                    torque = accelerator * motorTorque;
            }
            else if (brake > 0)
            {
                if (forwardSpeed > 0.5f)
                    stopping = brake * brakeTorque;
                else if (speedKmh < maxSpeed * 0.4f)
                    torque = -brake * motorTorque;
            }

            rearLeft.motorTorque = rearRight.motorTorque = torque;

            float angle = steer * maxSteerAngle /
            (1 + Mathf.Abs(forwardSpeed) * 0.18f);

            frontLeft.steerAngle = frontRight.steerAngle = angle;

            frontLeft.brakeTorque = frontRight.brakeTorque =
            rearLeft.brakeTorque = rearRight.brakeTorque = stopping;
            float ab = accelerator + brake;
            rb.linearDamping = ab > 0 ? 0.01f : 0.12f;
            return;
        }





    }
    void OnCollisionEnter(Collision collision)
    {

       
        if (!isHit)
        {
             Collider myCollider = collision.contacts[0].thisCollider;
            if (collision.gameObject.CompareTag("Wall"))
            {
                isHit = true;

                switch (myCollider.name)
                {
                    case "rigth front colliler":
                        stats.health1 -= damage;
                        break;
                    case "Left front colliler":
                        stats.health2 -= damage;
                        break;
                    case "left back colliler":
                        stats.health3 -= damage;
                        break;
                    case "rigth back colliler":
                        stats.health4 -= damage;
                        break;
                }
                StartCoroutine(hitCoolDown());
            }
        }

        if(collision.gameObject.CompareTag("Race"))
        {
            if(stats.Gas>=10)
            {

                stats.Gas -= 10;
                save.SaveCar(stats);
                Debug.Log("yüklendi;");
                SceneManager.LoadScene("Race");
            }
        }
    }
    IEnumerator hitCoolDown()
    {
        yield return new WaitForSeconds(1);
        isHit = false;
    }
    bool atGarage;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Garage"))
        {

            atGarage = true;
            StartCoroutine(Repair());

        }
    }

    void OnTriggerExit(Collider other)
    {
         if (other.CompareTag("Garage"))
        {

            atGarage = false;
        }
       
    }
    IEnumerator Repair()
    {
        while (atGarage)
        {
         

            if (stats.health1 < stats.healthPot.pot)
            {
                stats.health1 += 1;
            }
            if (stats.health2 < stats.healthPot.pot)
            {
                stats.health2 += 1;
            }
            if (stats.health3 < stats.healthPot.pot)
            {
                stats.health3 += 1;
            }
            if (stats.health4 < stats.healthPot.pot)
            {
                stats.health4 += 1;
            }
            yield return new WaitForSeconds(1);
        }


    }
}
