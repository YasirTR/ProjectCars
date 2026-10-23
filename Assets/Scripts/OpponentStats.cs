using System;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class OpponentStats : MonoBehaviour
{
    private NavMeshAgent car;
    void Awake()
    {
        car = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        car.speed = Random.Range(10f, 15f);
        car.angularSpeed = Random.Range(150f, 180f);
        car.acceleration = Random.Range(6f, 15f);
    }
}
