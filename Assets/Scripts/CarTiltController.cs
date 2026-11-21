using UnityEngine;
using UnityEngine.InputSystem; // Yeni Input Sistemi

public class CarTiltController : MonoBehaviour
{
    private Rigidbody rb;

    [Header("Hareket Ayarları")]
    [Tooltip("Telefonu yatırdığında arabanın ne kadar hızlı sağa/sola gideceği")]
    public float tiltSensitivity = 15f;

    [Tooltip("Arabanın gidebileceği en sol nokta (Yoldan çıkmaması için)")]

    public CarsMovement car;
    public bool isSteer;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (Accelerometer.current != null)
        {
            InputSystem.EnableDevice(Accelerometer.current);
        }
        else
        {
            Debug.LogWarning("Bu cihazda İvmeölçer (Accelerometer) bulunamadı!");
        }
    }

    private void FixedUpdate()
    {
        if (isSteer)
        {
            // Eğer cihazda ivmeölçer yoksa (örneğin bilgisayarda test ederken) kodu çalıştırma
            if (Accelerometer.current == null) return;

            // Sensörden gelen eğim verisini al (x, y, z olarak -1.0 ile 1.0 arası değer döner)
            Vector3 tilt = Accelerometer.current.acceleration.ReadValue();

            
            float tiltInput = tilt.x;
            

            // Eğim miktarını hızımızla çarpıyoruz
            float moveAmount = tiltInput * tiltSensitivity * Time.fixedDeltaTime;


            car.SetDriveInput(0, moveAmount, 0);
        }
        else
        {
            // Eğer cihazda ivmeölçer yoksa (örneğin bilgisayarda test ederken) kodu çalıştırma
            if (Accelerometer.current == null) return;

            // Sensörden gelen eğim verisini al (x, y, z olarak -1.0 ile 1.0 arası değer döner)
            Vector3 tilt = Accelerometer.current.acceleration.ReadValue();

            // Cihazı DİKEY (Portrait) tutuyorsan sağ/sol eğimi tilt.x verir.
            // Eğer oyunun YATAY (Landscape) ise bunu tilt.y yapman gerekebilir!
            float tiltInput = tilt.z;

            // Eğim miktarını hızımızla çarpıyoruz
            float moveAmount = -tiltInput * tiltSensitivity * Time.fixedDeltaTime;


            if (moveAmount > 0)
            {

                car.SetDriveInput(moveAmount, 0, 0);
            }
            else
            {
                car.SetDriveInput(-1, 0, Mathf.Abs(moveAmount));
            }

        }
       
    }
}