using UnityEngine;
using System.Collections;


[CreateAssetMenu(fileName = "Part", menuName = "Scriptable Objects/Part")]
public class Part : ScriptableObject
{
    public float pot;
    public int value;
    public bool motor, gearbox, tire, body;

    public Sprite sprite;

    [Header("Check")]
    public bool isBought;


}
