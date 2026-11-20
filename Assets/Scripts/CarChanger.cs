using UnityEngine;
    
public class CarChanger : MonoBehaviour
{
    public GameObject[] availableCars;
    public GameObject carPanel;
    private GameObject controlButtons;
    private CarCamera carCamera;
    
    
    void Awake()
    {
        carCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<CarCamera>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<CarsMovement>().everyWherePanel.SetActive(false);
            carPanel.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<CarsMovement>().everyWherePanel.SetActive(true);
            carPanel.SetActive(false);
        }
    }

    public void ChangeCar(int index)
    {
        Transform spawnTransform = GameObject.FindGameObjectWithTag("Player").transform;
        Destroy(GameObject.FindGameObjectWithTag("Player"));
        GameObject spawnedCar = Instantiate(availableCars[index], spawnTransform.position, spawnTransform.rotation);
        carCamera.SetTarget(spawnedCar.transform);
    }

    public void ClosePanel()
    {
        GameObject.FindGameObjectWithTag("Player").GetComponent<CarsMovement>().everyWherePanel.SetActive(true);
        carPanel.SetActive(false);
    }
}
