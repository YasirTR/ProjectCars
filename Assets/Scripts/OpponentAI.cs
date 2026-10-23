using System;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class OpponentAI : MonoBehaviour
{
    public NavMeshAgent car;
    public Transform[] points;
    private Transform currentDestination;
    private int destinationIndex;
    Vector3 offset;
    
    void Awake()
    {
        car = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        destinationIndex = 0;
        currentDestination = points[destinationIndex];
        car.SetDestination(currentDestination.position);
        offset = new Vector3(Random.Range(-2f, 2f), 0f, Random.Range(-2f, 2f));
    }

    void Update()
    {
        if (Vector3.Distance(transform.position, currentDestination.position) <= 4f)
        {
            offset = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f));
            if (destinationIndex < points.Length - 1)
            {
                
                destinationIndex += 1;
                currentDestination = points[destinationIndex];
                car.SetDestination(currentDestination.position + offset);
            }
            else
            {
                destinationIndex = 0;
                currentDestination = points[destinationIndex];
                car.SetDestination(currentDestination.position + offset);
            }
            
        }
    }
}
