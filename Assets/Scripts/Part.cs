using UnityEngine;
using System.Collections;


[CreateAssetMenu(fileName = "Part", menuName = "Scriptable Objects/Part")]
public class Part : ScriptableObject
{
    public float pot;
    public int value;
    public bool motor, gearbox, tire, body;

    [Header("Check")]
    public bool isBought;

}
