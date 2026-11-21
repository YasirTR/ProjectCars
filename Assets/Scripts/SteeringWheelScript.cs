using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class SteeringWheelScript : MonoBehaviour
{
    public float sensibility, angleOffset,tt;
    public bool isTurnig;
    public RectTransform rectTransform;
    private Canvas parentCanvas;
    public CarsMovement car;
    void Start()
    {

    }
    private void Awake()
    {
      
        parentCanvas = GetComponentInParent<Canvas>();

    }
    // Update is called once per frame
    void Update()
    {
        if (isTurnig)
        {
            if (Mouse.current == null) return;

            Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();

            Vector2 uiElementScreenPosition;

            if (parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                uiElementScreenPosition = rectTransform.position;
            }
            else
            {
                uiElementScreenPosition = RectTransformUtility.WorldToScreenPoint(parentCanvas.worldCamera, rectTransform.position);
            }

            Vector2 direction = mouseScreenPosition - uiElementScreenPosition;

            float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            targetAngle += angleOffset;
            targetAngle = Mathf.Clamp(targetAngle, -90f, 90f);
            tt = targetAngle;
            Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);
            rectTransform.rotation = Quaternion.Slerp(rectTransform.rotation, targetRotation, Time.deltaTime * sensibility);
            car.SetDriveInput(0, (targetAngle / -90), 0);
        }
    }


    
    public void ChangeBool(bool a)
    {
        isTurnig = a;
    }
}
