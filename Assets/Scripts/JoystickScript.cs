using UnityEngine;
using UnityEngine.InputSystem;

public class JoystickScript : MonoBehaviour
{
    public bool isVertical, isHorizontal,isCliking;
    public RectTransform Handle;
    Vector2 pos, pos1;
    public Vector2 offset;
    public float sensibility;
    public CarsMovement car;
    void Start()
    {
        if (isHorizontal || isVertical)
        {
            pos1 = Handle.position;

        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Pointer.current == null) return;
        if (isCliking)
        {
            
            Vector2 mouseScreenPosition = Pointer.current.position.ReadValue();
            if (isVertical)
            {

                pos.y = mouseScreenPosition.y * sensibility;
                pos.y = Mathf.Clamp(pos.y, -100, 100);

            }
            if (isHorizontal)
            {
                pos.x = mouseScreenPosition.x * sensibility;
                pos.x = Mathf.Clamp(pos.x, -100 , 100)+pos1.x;

            }
           

            
            Handle.position = pos + pos1+offset;

            car.SetDriveInput(pos.y / 100, pos.x / 100, pos.y > 0 ? 0 : Mathf.Abs(pos.y / 100));

        }

    }

    public void SetBool(bool b)
    {
        isCliking = b;
    }
}
