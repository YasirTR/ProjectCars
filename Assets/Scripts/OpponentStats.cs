using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class OpponentStats : MonoBehaviour
{
    private NavMeshAgent car;
    public Stats stat;
    void Awake()
    {
        car = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        StartCoroutine(wait());  
    }

    IEnumerator wait()
    {
        yield return new WaitForSeconds(.25f);
         float speed = Random.Range(0.2f, 0.29f);
        car.speed = stat.maxSpeed * speed;
        car.angularSpeed = Random.Range(100f, 160f);
        car.acceleration = Random.Range(6f, 15f);
    }
}
