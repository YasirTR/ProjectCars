using System;
using System.Collections;
using CarsTrainer.TrafficRacer;
using TMPro;
using UnityEngine;

public class CarChanger : MonoBehaviour
{
    public GameObject[] availableCars;
    public GameObject carPanel,lockIcon,buyButton,chooseButton;
    public GameObject mainCamera, garageCamera;
    public Transform standPos;
    [Header("Garage Type")]
    [SerializeField] private bool isRepairGarage;
    [Header("Garage Entry")]
    [SerializeField, Min(0.1f)] private float entryTransitionDuration = 1.5f;
    [Header("Garage Exit")]
    public Transform exitPos;
    [SerializeField, Min(0.1f)] private float transitionDuration = 1.5f;
    [SerializeField, Min(0.1f)] private float exitSpeed = 4.5f;
    public TextMeshProUGUI speedText, turboText, healthText, gripText, torqueText, gasText;
    public TextMeshProUGUI[] healthT;
    
    public void UpdateHealth(Stats currentPlayer)
    {
       for (int i = 0; i < healthT.Length; i++)
            {
                healthT[i].text = currentPlayer.health[i].ToString("F0");
            }
    }
    

    public event Action SelectionClosed;
    public bool IsInGarage { get; private set; }
    public bool IsTransitioning { get; private set; }
    public CarsMovement CurrentCar { get; private set; }
    private CarCamera carCamera;
    private Camera viewCamera;
    private int currentCarIndex;
    private bool returnToMenu;
    private RigidbodyConstraints originalConstraints;
    private GameObject vehicleUi;
    private bool vehicleUiWasActive;
    private bool raceHudWasActive;
    private bool garageHudWasActive;

    private void Awake()
    {
        carCamera = mainCamera.GetComponent<CarCamera>();
        viewCamera = mainCamera.GetComponent<Camera>();
    }

    private void Start()
    {
        garageCamera.SetActive(false);
        carPanel.SetActive(false);
    }

    public void EnterGarage(CarsMovement car, bool showSelection)
    {
        if (IsInGarage || IsTransitioning || car == null) return;
        IsInGarage = true;
        CurrentCar = car;
        string modelName = car.name.Replace("(Clone)", "");
        for (int i = 0; i < availableCars.Length; i++)
            if (availableCars[i].name == modelName) { currentCarIndex = i; break; }
        raceHudWasActive = car.raceHud.activeSelf;
        garageHudWasActive = car.garageHud.activeSelf;
        LockCar();
        car.SetAtGarage(isRepairGarage);
        carCamera.SetTarget(car.transform);
        carCamera.enabled = false;
        mainCamera.SetActive(true);
        garageCamera.SetActive(false);
        // Garaj kamerası bir kadraj referansı; görüntüyü ve geçişi ana kamera üretir.
        carPanel.SetActive(false);
        returnToMenu = !showSelection;
        UpdateStatPanel();
        if (showSelection)
        {

            CarsMovement movement = car.GetComponent<CarsMovement>();
            Rigidbody rb = car.GetComponent<Rigidbody>();
            
            UpdateStatPanel();
            garageCamera.SetActive(true);
            mainCamera.SetActive(false);
            if(healthT.Length==0)
            {
                movement.everyWherePanel.SetActive(false);
            }
            
            movement.garagePanel.SetActive(false);
            movement.ClearDriveInput();
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            car.transform.position = standPos.position;
            car.transform.rotation = standPos.rotation;
            
            carPanel.SetActive(true);
            IsTransitioning = true;
            StartCoroutine(EnterGarageCamera());
        }
        else
        {
            // İlk açılış menüsü doğrudan garaj kadrajında başlar.
            viewCamera.transform.SetPositionAndRotation(garageCamera.transform.position, garageCamera.transform.rotation);
            viewCamera.fieldOfView = garageCamera.GetComponent<Camera>().fieldOfView;
        }
    }

    private IEnumerator EnterGarageCamera()
    {
        Vector3 startPosition = viewCamera.transform.position;
        Quaternion startRotation = viewCamera.transform.rotation;
        float startFov = viewCamera.fieldOfView;
        Camera garageView = garageCamera.GetComponent<Camera>();
        float elapsed = 0f;
        while (elapsed < entryTransitionDuration)
        {
            mainCamera.SetActive(true);
            garageCamera.SetActive(false);
            carPanel.SetActive(false);
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / entryTransitionDuration));
            viewCamera.transform.SetPositionAndRotation(
                Vector3.Lerp(startPosition, garageCamera.transform.position, t),
                Quaternion.Slerp(startRotation, garageCamera.transform.rotation, t));
            viewCamera.fieldOfView = Mathf.Lerp(startFov, garageView.fieldOfView, t);
            yield return null;
        }
        IsTransitioning = false;
        carPanel.SetActive(true);
    }

    private void LockCar()
    {
        var body = CurrentCar.GetComponent<Rigidbody>();
        originalConstraints = body.constraints;
        CurrentCar.SetDrivingLocked(true);
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.position = standPos.position;
        body.rotation = standPos.rotation;
        CurrentCar.transform.SetPositionAndRotation(standPos.position, standPos.rotation);
        body.constraints = RigidbodyConstraints.FreezeAll;
        vehicleUi = CurrentCar.hud.gameObject;
        vehicleUiWasActive = vehicleUi.activeSelf;
        vehicleUi.SetActive(false);
    }

    public void OpenSelectionFromMenu()
    {
        if (!IsInGarage || IsTransitioning) return;
        returnToMenu = true;
        carPanel.SetActive(true);
        UpdateStatPanel();
    }

    private void OnTriggerEnter(Collider other)
    {
        var car = other.attachedRigidbody != null ? other.attachedRigidbody.GetComponent<CarsMovement>() : null;
        if (car != null && car.CompareTag("Player") && !car.DrivingLocked) EnterGarage(car, true);
        other.GetComponent<CarsMovement>().garagePanel = carPanel;
    }

    // Başlangıç menüsünden diğer garaj ekranına geçerken mevcut aracı devret.
    public CarsMovement ReleaseForMenuTransfer()
    {
        if (!IsInGarage || IsTransitioning) return null;
        carPanel.SetActive(false);
        CurrentCar.GetComponent<Rigidbody>().constraints = originalConstraints;
        CurrentCar.SetDrivingLocked(false);
        CurrentCar.SetAtGarage(false);
        vehicleUi.SetActive(vehicleUiWasActive);
        IsInGarage = false;
        return CurrentCar;
    }

    public void ChangeCar(int indexValue)
    {
        if (isRepairGarage || !IsInGarage || IsTransitioning || availableCars.Length == 0) return;
        currentCarIndex = (currentCarIndex + indexValue % availableCars.Length + availableCars.Length) % availableCars.Length;
        var previous = CurrentCar.gameObject;
        CarsMovement pCar = CurrentCar;
        // Eski aracın OnDisable çağrısı yeni aracın input action'larını kapatmamalı.
        previous.SetActive(false);
        var spawned = Instantiate(availableCars[currentCarIndex], standPos.position, standPos.rotation);
        CurrentCar = spawned.GetComponent<CarsMovement>();
        CurrentCar.raceHud.SetActive(raceHudWasActive);
        CurrentCar.garageHud.SetActive(garageHudWasActive);
        LockCar();
        carCamera.SetTarget(CurrentCar.transform);
        Destroy(previous);
        StartCoroutine(RefreshStatsAfterStart());
        Debug.Log(pCar.isBought);
        
    }
    public void BuyCar(int amount)
    {
        if(GameManager.Instance.ChechGold(amount))
        {
            CurrentCar.isBought = 1;
            buyButton.SetActive(false);
            chooseButton.SetActive(true);
            CurrentCar.save.SaveCar(CurrentCar.stats);
        }
    }
   
    private IEnumerator RefreshStatsAfterStart()
    {
        yield return null;
        if (IsInGarage && CurrentCar != null) UpdateStatPanel();
        
    }

    public void ClosePanel()
    {
        if (IsTransitioning) return;
        carPanel.SetActive(false);
        if (returnToMenu) SelectionClosed?.Invoke();
        else BeginDriving();
        GameManager.Instance.GetComponent<Save>().contiune = CurrentCar.gameObject.GetComponent<ContiuneScript>();
    }

    public void BeginDriving()
    {

        Debug.Log(IsInGarage);
        if (!IsInGarage || IsTransitioning) return;
        carPanel.SetActive(false);
        IsTransitioning = true;
        StartCoroutine(ExitGarage());
    }

    private IEnumerator ExitGarage()
    {
        Vector3 startPosition = CurrentCar.transform.position;
        Vector3 startOffset = viewCamera.transform.position - startPosition;
        Quaternion startRotation = viewCamera.transform.rotation;
        float startFov = viewCamera.fieldOfView;
        var body = CurrentCar.GetComponent<Rigidbody>();
        Vector3 forward = CurrentCar.transform.forward;
        Vector3 destination = exitPos != null ? exitPos.position : standPos.position + standPos.forward * 14f;
        float exitDistance = Mathf.Max(1f, Vector3.Dot(destination - startPosition, forward));
        body.constraints = originalConstraints;
        carCamera.SetTarget(CurrentCar.transform);
        float elapsed = 0f;
        float distance = 0f;
        while (distance < exitDistance || elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;
            distance = Mathf.Max(0f, Vector3.Dot(CurrentCar.transform.position - startPosition, forward));
            float speed = Vector3.Dot(body.linearVelocity, forward);
            CurrentCar.SetDriveInput(Mathf.Clamp((exitSpeed - speed) * 0.5f, 0f, 0.65f), 0f, 0f);

            // Önce garajdan uzaklaş, ardından aracın çevresinden arka takip açısına dön.
            float progress = Mathf.InverseLerp(exitDistance * 0.35f, exitDistance, distance);
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Min(progress, elapsed / transitionDuration));
            carCamera.GetDrivingPose(out Vector3 position, out Quaternion rotation, out float fov);
            Vector3 offset = Vector3.Slerp(startOffset, position - CurrentCar.transform.position, t);
            Vector3 cameraPosition = CurrentCar.transform.position + offset;
            Quaternion lookRotation = Quaternion.LookRotation(CurrentCar.transform.position + Vector3.up * 1.2f - cameraPosition, Vector3.up);
            viewCamera.transform.SetPositionAndRotation(cameraPosition, Quaternion.Slerp(startRotation, lookRotation, t));
            viewCamera.fieldOfView = Mathf.Lerp(startFov, fov, t);
            yield return null;

            // Bir engel veya sürüşe elverişsiz araç seçimi menüyü kilitlemesin.
            if (elapsed > 20f && distance < exitDistance)
            {
                CurrentCar.ClearDriveInput();
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
                body.constraints = RigidbodyConstraints.FreezeAll;
                IsTransitioning = false;
                returnToMenu = false;
                carPanel.SetActive(true);
                yield break;
            }
        }
        body.constraints = originalConstraints;
        CurrentCar.SetDrivingLocked(false);
        vehicleUi.SetActive(vehicleUiWasActive);
        CurrentCar.everyWherePanel.SetActive(true);
        carCamera.enabled = true;
        IsInGarage = false;
        IsTransitioning = false;
        CurrentCar.save.SaveCar(CurrentCar.stats);
        StopAllCoroutines();
    }

    private void UpdateStatPanel()
    {
        if (CurrentCar == null) return;
        if (!isRepairGarage)
        {
            var stats = CurrentCar.GetComponent<Stats>();
            speedText.text = stats.maxSpeed.ToString("F0");
            turboText.text = stats.turbo.ToString("F0");
            gripText.text = stats.grip.ToString("F0");
            torqueText.text = stats.torque.ToString("F0");
            gasText.text = stats.Gas.ToString("F0");
            if (CurrentCar.isBought == 1)
            {
                lockIcon.SetActive(false);
                buyButton.SetActive(false);
                chooseButton.SetActive(true);
            }
            else
            {
                lockIcon.SetActive(true);
                buyButton.SetActive(true);
                chooseButton.SetActive(false);

            }
        }
        else
        {
            for (int i = 0; i < healthT.Length; i++)
            {
                healthT[i].text = CurrentCar.stats.health[i].ToString("F0");
            }
            StartCoroutine(UpdateHealthText());
        }

    }
    IEnumerator UpdateHealthText()
    {
        while(IsInGarage)
        {
            
            yield return new WaitForSeconds(15);
            UpdateStatPanel();
        }
        

    }
}
