using System;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Splines;
using Random = UnityEngine.Random;
using Unity.Mathematics;
using System.Collections.Generic;

public class OpponentAI : MonoBehaviour
{
    public NavMeshAgent car;
    public List<Vector3> points;
    private Vector3 currentDestination;
    private int destinationIndex;
    Vector3 offset;
    public SplineContainer splineContainer;
    
    void Awake()
    {
        car = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        Spline spline = splineContainer.Spline;
        for (int i = 0; i <spline.Knots.Count(); i++)
        {
           BezierKnot knot = spline[i];

            float3 localPosition = knot.Position;

            
            Vector3 worldPosition = splineContainer.transform.TransformPoint(localPosition);
            points.Add(worldPosition);
        }
        destinationIndex = 0;
        
        for (int i = 1; i < points.Count; i++)
        {
            if (Vector3.Distance(points[i - 1], transform.position) > Vector3.Distance(points[i], transform.position))
            {
                destinationIndex = i;
            }
        }
        currentDestination = points[destinationIndex];
        car.SetDestination(currentDestination);
        
        offset = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f));
    }

    void Update()
    {
        if (Vector3.Distance(transform.position, currentDestination) <= 2f)
        {
            offset = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f));
            if (destinationIndex < points.Count - 1)
            {

                destinationIndex += 1;
                currentDestination = points[destinationIndex];
                car.SetDestination(currentDestination + offset);
            }
            else
            {
                destinationIndex = 0;
                currentDestination = points[destinationIndex];
                car.SetDestination(currentDestination + offset);
            }

        }
    }
}
