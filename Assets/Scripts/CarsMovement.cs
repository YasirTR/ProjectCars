
using System;
using System.Collections;
using Unity.Mathematics;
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

    public Transform fRWheelMesh, fLWheelMesh, rRWheelMesh, rLWheelMesh;



    [Header("Car Settings")]

    public float motorTorque = 1500f;
    public float maxSpeed;
    public float brakeTorque = 3000f;
    public float maxSteerAngle = 30f;
    public float steeringSpeed = 2f, unSteeringSpeed = 3f, gasPedalSpeed = 1f, brakePedalSpeed = 1f, handBrakeSpeed = 10f;
    // Targets belong to the active input source. The values below them are the
    // smoothed values that are actually applied to the WheelColliders.
    float targetAccelerator, targetSteer, targetBrake, targetHandBrake;
    float accelerator, steer, brake, handBrake;
    public int carNumber;
    public int isBought;

    [Header("Other")]
    public Stats stats;
    public Rigidbody rb;
    bool isHit;
    public float speed;
    [SerializeField] private CarAudio carAudio;
    public Save save;
    public bool gamepad;
    public bool miniGameControls;
    private int steerInput;
    public bool pressedGas, pressedBrake, pressedHandbrake;
    private bool usesExternalDriveInput;
    public bool DrivingLocked { get; private set; }

    public void SetDrivingLocked(bool locked)
    {
        DrivingLocked = locked;
        ClearDriveInput();
    }

    public CarHud hud;
    public int damage;

    [Header("Panels")]
    public GameObject garageHud;
    public GameObject raceHud, marketPanel, everyWherePanel, garagePanel;
    public GameObject ResetButton;

    public RaceScripts race;

    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        
      
        if (SceneManager.GetActiveScene().name == "SampleScene")
        {
            raceHud.SetActive(false);
            garageHud.SetActive(true);
        }
        else if (SceneManager.GetActiveScene().name == "CircularTrack")
        {
            raceHud.SetActive(true);
            garageHud.SetActive(false);
        }

        if (carAudio == null) carAudio = GetComponent<CarAudio>();
        if (carAudio != null) carAudio.SetEngineRunning(isActiveAndEnabled);
        
    }

    void Start()
    {
        GameManager.Instance.car = GetComponent<CarsMovement>();
        stats = save.Loadcar(stats);
        Time.timeScale = 1;
        StartCoroutine(ResetChech());
        
            }
    #region Buttons
    public void RightButton()
    {
        steerInput = 1;
    }
    public void steerReset()
    {
        steerInput = 0;
    }
    public void LeftButton()
    {
        steerInput = -1;
    }
    public void acceleratorReset()
    {
        pressedGas = false;
        pressedBrake = false;
        pressedHandbrake = false;

    }
    public void ForwardButton()
    {
        pressedGas = true;
    }
    public void BrakeButton()
    {
        pressedBrake = true;
    }

    public void HanBrakeButton()
    {
        pressedHandbrake = true;
    }


    #endregion
    #region kontroller 2

    [Header("Input")]
    public InputActionReference throttleAction;
    public InputActionReference steerAction;
    public InputActionReference brakeAction;
    public InputActionReference handBrakeAction;


    private void OnEnable()
    {
        if(!miniGameControls)
        {
            save = GameManager.Instance.gameObject.GetComponent<Save>();

        }
        
        stats.setStats();
        if (carAudio != null) carAudio.SetEngineRunning(true);
        GameManager.Instance.car = this.GetComponent<CarsMovement>();
        throttleAction.action.Enable();
        steerAction.action.Enable();
        brakeAction.action.Enable();
        handBrakeAction.action.Enable();
        stats.setStats();
    }

    private void OnDisable()
    {
        if (carAudio != null) carAudio.SetEngineRunning(false);
        throttleAction.action.Disable();
        steerAction.action.Disable();
        brakeAction.action.Disable();
        handBrakeAction.action.Disable();
    }

    #endregion

    public void SetDriveInput(float throttle, float steering, float braking)
    {
        usesExternalDriveInput = true;
        if (throttle != 0) { accelerator = throttle; targetAccelerator = 0; }
        if (steering != 0) { steer = steering;  targetSteer = 0; }
        if (braking != 0) { brake = braking; targetBrake = 0; }
        

       
        targetHandBrake = pressedHandbrake ? 1f : 0f;
    }
    public void UpdateSpeed(int speed)
    {
        stats.maxSpeed += speed;
        stats.torque += 10 * speed;
    }
    float travelledOrigin;
    public void ClearDriveInput()
    {
        usesExternalDriveInput = false;
        pressedGas = pressedBrake = pressedHandbrake = false;
        steerInput = 0;
        targetAccelerator = targetSteer = targetBrake = targetHandBrake = 0;
        accelerator = steer = brake = handBrake = 0;
        foreach (var wheel in new[] { frontLeft, frontRight, rearLeft, rearRight })
            if (wheel != null) { wheel.motorTorque = 0; wheel.brakeTorque = 0; wheel.steerAngle = 0; }
    }

    private void FixedUpdate()
    {
        if (DrivingLocked && !usesExternalDriveInput) return;
        ReadInputTargets();
        SmoothInput();

        if (miniGameControls)
        {
            if (200 <= Mathf.Abs(travelledOrigin - transform.position.z))
            {
                travelledOrigin = transform.position.z;
                UpdateSpeed(3);

            }
            motorTorque = Mathf.Max(0, stats.torque);
           
            maxSpeed = Mathf.Max(0, stats.maxSpeed);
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
            hud.updateKMH(speedKmh);
           
            return;
        }
        else
        {
          
            motorTorque = Mathf.Max(0, stats.torque);
            maxSpeed = Mathf.Max(0, stats.maxSpeed);
            maxSteerAngle = Mathf.Clamp(stats.grip, 0, 45);

            float forwardSpeed = Vector3.Dot(rb.linearVelocity, transform.forward);
            float speedKmh = rb.linearVelocity.magnitude * 3.6f;
            hud.updateKMH(speedKmh);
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
            UpdateHandbrake(handBrake, stopping);
            ApplyDriftRotation(speedKmh);

            float ab = accelerator + brake;
            rb.linearDamping = ab > 0 ? 0.01f : 0.12f;
            return;
        }





    }

    private void Update()
    {
        
        stats.Gas += Time.deltaTime / 60;
        frontLeft.GetWorldPose(out Vector3 fLPos, out Quaternion fLRot);
        frontRight.GetWorldPose(out Vector3 fRPos, out Quaternion fRRot);
        rearLeft.GetWorldPose(out Vector3 rLPos, out Quaternion rLRot);
        rearRight.GetWorldPose(out Vector3 rRPos, out Quaternion rRRot);

        fLWheelMesh.SetPositionAndRotation(fLPos, fLRot);
        fRWheelMesh.SetPositionAndRotation(fRPos, fRRot);
        rLWheelMesh.SetPositionAndRotation(rLPos, rLRot);
        rRWheelMesh.SetPositionAndRotation(rRPos, rRRot);

        speed = rb.linearVelocity.magnitude * 3.6f;
        if (carAudio != null)
        {
            float forwardSpeedKmh = Mathf.Abs(Vector3.Dot(rb.linearVelocity, transform.forward)) * 3.6f;
            float gasInput = brake > 0f ? 0f : Mathf.Clamp01(accelerator);
            carAudio.SetInput(forwardSpeedKmh / Mathf.Max(1f, maxSpeed), gasInput);
        }
    }

    void ReadInputTargets()
    {
        // Garaj çıkışı gibi kontrollü sürüşler oyuncu girdisinden önceliklidir.

        if (gamepad)
        {
            targetAccelerator = Mathf.Clamp01(throttleAction.action.ReadValue<float>());
            targetSteer = Mathf.Clamp(steerAction.action.ReadValue<float>(), -1, 1);
            targetBrake = Mathf.Clamp01(brakeAction.action.ReadValue<float>());
            targetHandBrake = Mathf.Clamp01(handBrakeAction.action.ReadValue<float>());
            return;
        }
        if (usesExternalDriveInput) return;


        targetSteer = steerInput;
        targetAccelerator = pressedGas ? 1f : 0f;
        targetBrake = pressedBrake ? 1f : 0f;
        targetHandBrake = pressedHandbrake ? 1f : 0f;

        
        if (miniGameControls && targetBrake <= 0f)
        {
            targetAccelerator = 0.5f;
        }
    }

    void SmoothInput()
    {
        if (targetSteer != 0 ||gamepad)
        {
            float steerRate = Mathf.Approximately(targetSteer, 0f) ? unSteeringSpeed : steeringSpeed;
            steer = Mathf.Lerp(steer, targetSteer, steerRate * Time.fixedDeltaTime);
        }
       
        if (pressedGas || gamepad)
        {
            accelerator = Mathf.MoveTowards(accelerator, targetAccelerator,
           (targetAccelerator > accelerator ? gasPedalSpeed : gasPedalSpeed * 5f) * Time.fixedDeltaTime);
        }
        else
        {
           accelerator = Mathf.MoveTowards(accelerator, 0,
           (0 > accelerator ? gasPedalSpeed : gasPedalSpeed * 5f) * Time.fixedDeltaTime);
        }
        if (pressedBrake||gamepad)
        {
            brake = Mathf.MoveTowards(brake, targetBrake, (targetBrake > brake ? brakePedalSpeed : brakePedalSpeed * 5f) * Time.fixedDeltaTime);
        }
        else
        {
            brake = Mathf.MoveTowards(brake, 0, (0 > brake ? brakePedalSpeed : brakePedalSpeed * 5f) * Time.fixedDeltaTime);
        }
        
        handBrake = Mathf.MoveTowards(handBrake, targetHandBrake, handBrakeSpeed * Time.fixedDeltaTime);
    }

    void UpdateHandbrake(float handBrake, float stopping)
    {
        float handbrakeAmount = Mathf.Clamp01(handBrake);

        // Ön tekerleklerde yalnızca normal fren
        frontLeft.brakeTorque = stopping;
        frontRight.brakeTorque = stopping;

        // Arka tekerleklerde normal fren veya el freni
        float rearBrake = Mathf.Max(
            stopping,
            handbrakeAmount * brakeTorque
        );


        rearLeft.brakeTorque = rearBrake;
        rearRight.brakeTorque = rearBrake;

        // Arka tekerleklerin yana tutuşunu azalt
        float targetGrip = Mathf.Lerp(
            normalGrip,
            driftGrip*stats.grip/10,
            handbrakeAmount
        );

        SetRearGrip(targetGrip);
    }

    void ApplyDriftRotation(float speedKmh)
    {
        if (handBrake <= 0.1f || speedKmh < 10)
            return;

        float driftAmount = Mathf.Clamp01(handBrake);

        rb.AddTorque(
            transform.up * steer * 3 * driftAmount,
            ForceMode.Acceleration
        );
    }
    [SerializeField] float normalGrip = 1.8f;
    [SerializeField] float driftGrip = 0.55f;
    [SerializeField] float driftTransitionSpeed = 8f;
    void SetRearGrip(float targetGrip)
    {
        WheelFrictionCurve left = rearLeft.sidewaysFriction;
        WheelFrictionCurve right = rearRight.sidewaysFriction;

        left.stiffness = Mathf.MoveTowards(
            left.stiffness,
            targetGrip,
            driftTransitionSpeed * Time.fixedDeltaTime
        );

        right.stiffness = Mathf.MoveTowards(
            right.stiffness,
            targetGrip,
            driftTransitionSpeed * Time.fixedDeltaTime
        );

        rearLeft.sidewaysFriction = left;
        rearRight.sidewaysFriction = right;
    }
    void OnCollisionEnter(Collision collision)
    {
        
        if (!isHit)
        {
            Collider myCollider = collision.contacts[0].thisCollider;
            if (collision.gameObject.CompareTag("Wall"))
            {
                isHit = true;
                carAudio.PlayCrashSound();
                
                switch (myCollider.name)
                {
                    case "rigth front colliler":
                        stats.health[0] -= damage;
                        if(stats.health[0]<=0)
                        {
                            race.StopForHealth();
                        }
                        break;
                    case "Left front colliler":
                        stats.health[1] -= damage;
                         if(stats.health[1]<=0)
                        {
                            race.StopForHealth();
                        }
                        break;
                    case "left back colliler":
                        stats.health[2] -= damage;
                         if(stats.health[2]<=0)
                        {
                            race.StopForHealth();
                        }
                        break;
                    case "rigth back colliler":
                        stats.health[3] -= damage;
                         if(stats.health[3]<=0)
                        {
                            race.StopForHealth();
                        }
                        break;
                }
                carAudio.PlayCrashSound();
                hud.updateRaceHud();
                StartCoroutine(hitCoolDown());
            }
        }

       
    }
    IEnumerator hitCoolDown()
    {
        yield return new WaitForSeconds(1);
        isHit = false;
    }
    [Header("Repair Garage")]
    public bool atGarage;
    private Coroutine repairRoutine;

    public void SetAtGarage(bool value)
    {
        atGarage = value;
        if (value)
        {
            if (repairRoutine == null) repairRoutine = StartCoroutine(Repair(null));
        }
        else if (repairRoutine != null)
        {
            StopCoroutine(repairRoutine);
            repairRoutine = null;
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Race"))
        {
            if (other.name == "Race")
            {
                if (stats.Gas >= 10)
                {

                    stats.Gas -= 10;
                    save.SaveCar(stats);
                    SceneManager.LoadScene("CircularTrack");
                }
            }
            if (other.gameObject.name == "CircularTrack")
            {
                if (stats.Gas >= 1)
                {

                    stats.Gas -= 1;
                    save.SaveCar(stats);

                    SceneManager.LoadScene("CircularTrack");
                }
            }
            if (other.gameObject.name == "Refleks pist")
            {
                if (stats.Gas >= 1)
                {

                    stats.Gas -= 1;
                    save.SaveCar(stats);

                    SceneManager.LoadScene("Refleks pist");
                }
            }
            if (other.gameObject.name == "TrafficRacer")
        {
            if (stats.Gas >= 1)
            {
                if (stats.Gas >= 1)
                {

                    stats.Gas -= 1;
                    save.SaveCar(stats);

                    SceneManager.LoadScene("TrafficRacer");
                }
            }

        }

        }
       
       
        if (other.CompareTag("Garage"))
        {

            atGarage = true;
            StartCoroutine(Repair(other.GetComponent<CarChanger>()));
            SetAtGarage(true);

        }
        if (other.CompareTag("Market"))
        {
            marketPanel.SetActive(true);
            everyWherePanel.SetActive(false);


        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Garage"))
        {

          
            SetAtGarage(false);
        }


        if (other.CompareTag("Market"))
        {
            marketPanel.SetActive(false);
            everyWherePanel.SetActive(true);


        }

    }
    IEnumerator Repair(CarChanger car)
    {
        while (atGarage)
        {

            for (int i = 0; stats.healthPot != null && i < stats.health.Length; i++)
            {
                if (stats.health[i] < stats.healthPot.pot)
                {
                    stats.health[i] += 1;

                }
                
            }
            hud.UpdateGarageHud();
            if(car!= null)
            {
                car.UpdateHealth(stats);

            }

            yield return new WaitForSeconds(60);
        }


    }
    public void Reset()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, -transform.up, out hit, 25))
        {
            Vector3 rot = hit.collider.transform.rotation.eulerAngles;
            rot -= new Vector3(0, 170, 0);
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.rotation = Quaternion.Euler(rot);
            ResetButton.SetActive(false);
        }
    }
        public void CheckForReset()
    {
         RaycastHit hit;

        if (Physics.Raycast(transform.position, -transform.up, out hit, 25))
        {
            Vector3 rot = hit.collider.transform.rotation.eulerAngles;
            Vector3 Prot = transform.rotation.eulerAngles;
            if (Mathf.Abs(rot.y - Prot.y) < 45)
            {
                ResetButton.SetActive(true);
            }
            else
            {
                ResetButton.SetActive(false);

            }

        }
    }
    IEnumerator ResetChech()
    {

        while (true)
        {
            CheckForReset();
            yield return new WaitForSeconds(1);

        }

    }
}

