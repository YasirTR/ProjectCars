using UnityEngine;
using UnityEngine.InputSystem;

public class CarsMovement : MonoBehaviour
{
    InputSystem_Actions inputsystem;
    void Start()
    {
        inputsystem = new InputSystem_Actions();
    }

    // Update is called once per frame
    void Update()
    {

    }
    public double value;
    private void denem(InputAction.CallbackContext context)
    {
        value = context.ReadValue<double>();
    }
    
    void OnEnable()
    {
        inputsystem.Player.Newaction.performed += denem;
        inputsystem.Enable();

    }

}
