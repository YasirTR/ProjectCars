using System;
using UnityEngine;

public class MarketPanel : MonoBehaviour
{
    public GameObject marketPanel;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<CarsMovement>().everyWherePanel.SetActive(false);
            marketPanel.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<CarsMovement>().everyWherePanel.SetActive(true);
            marketPanel.SetActive(false);
        }
    }

    public void CloseMarketPanel()
    {
        GameObject.FindGameObjectWithTag("Player").GetComponent<CarsMovement>().everyWherePanel.SetActive(true);
        marketPanel.SetActive(false);
    }
}
