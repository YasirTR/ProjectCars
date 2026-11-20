using TMPro;
using UnityEngine;
    
public class CarChanger : MonoBehaviour
{
    public GameObject[] availableCars;
    public GameObject carPanel;
    private GameObject controlButtons;
    private CarCamera carCamera;
    public GameObject mainCamera, garageCamera;
    public Transform standPos;
    private int currentCarIndex = 0;
    public TextMeshProUGUI speedText, turboText, healthText, gripText, torqueText, gasText;
    
    
    void Awake()
    {
        carCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<CarCamera>();
    }

    void Start()
    {
        garageCamera.SetActive(false);
        carPanel.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CarsMovement movement = other.GetComponent<CarsMovement>();
            Rigidbody rb = other.GetComponent<Rigidbody>();
            
            UpdateStatPanel();
            garageCamera.SetActive(true);
            mainCamera.SetActive(false);
            
            movement.everyWherePanel.SetActive(false);
            movement.raceHud.SetActive(false);
            movement.ClearDriveInput();
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            other.transform.position = standPos.position;
            other.transform.rotation = standPos.rotation;
            
            carPanel.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            mainCamera.SetActive(true);
            garageCamera.SetActive(false);
            other.GetComponent<CarsMovement>().everyWherePanel.SetActive(true);
            carPanel.SetActive(false);
        }
    }

    public void ChangeCar(int indexValue)
    {
        currentCarIndex += indexValue;
        if (currentCarIndex >= availableCars.Length)
        {
            currentCarIndex = 0;
        }

        if (currentCarIndex < 0)
        {
            currentCarIndex = availableCars.Length - 1;
        }
        
        Transform spawnTransform = GameObject.FindGameObjectWithTag("Player").transform;
        Destroy(GameObject.FindGameObjectWithTag("Player"));
        GameObject spawnedCar = Instantiate(availableCars[currentCarIndex], spawnTransform.position, spawnTransform.rotation);
        spawnedCar.GetComponent<CarsMovement>().raceHud.SetActive(false);
        carCamera.SetTarget(spawnedCar.transform);
        UpdateStatPanel();
    }

    public void ClosePanel()
    {
        mainCamera.SetActive(true);
        garageCamera.SetActive(false);
        GameObject.FindGameObjectWithTag("Player").GetComponent<CarsMovement>().everyWherePanel.SetActive(true);
        carPanel.SetActive(false);
    }

    void UpdateStatPanel()
    {
        Stats currentPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<Stats>();
        speedText.text = currentPlayer.maxSpeed.ToString("F0");
        turboText.text = currentPlayer.turbo.ToString("F0");
        //healthText.text = currentPlayer.health.ToString();
        gripText.text = currentPlayer.grip.ToString("F0");
        torqueText.text = currentPlayer.torque.ToString("F0");
        gasText.text = currentPlayer.Gas.ToString("F0");
    }
}
