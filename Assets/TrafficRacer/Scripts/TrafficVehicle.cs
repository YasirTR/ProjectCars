using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

namespace CarsTrainer.TrafficRacer
{
    public sealed class TrafficVehicle : MonoBehaviour
    {
        public int Lane { get; private set; }
        public float Speed,HitSpeed;
        bool isChanging,isHit;
        public Rigidbody Body { get; private set; }
        public enum DriverType
        {

            Slower,
            LineChnager,
            Hitter,
            PlayerEnemy,
            player,
        }
        public DriverType driver;
        public Vector3 Position => Body.position;
        float oldPos, newPos;
        public LayerMask layer;
        void Awake() => Body = GetComponent<Rigidbody>();


        public void Spawn(int lane, float laneWidth, float z, float speed, Material material)
        {
            
            Lane = lane;
            Speed = speed * Random.Range(0.5f, 1.2f);
            // Activate first: enabling a pooled Rigidbody restores its transform pose.
            gameObject.SetActive(true);
            Body.position = new Vector3((lane - 1.5f) * laneWidth, 0.85f, z);
            Body.rotation = Quaternion.identity;
            GetComponent<Renderer>().sharedMaterial = material;
            int r = Random.Range(0, 8);
            switch (r)
            {

                case 0:
                    driver = DriverType.Slower;
                    break;
                case 1:
                    driver = DriverType.Hitter;
                    break;
                case 2:
                    driver = DriverType.Hitter;
                    break;
                case 3:
                    driver = DriverType.LineChnager;
                    break;
                case 4:
                    driver = DriverType.LineChnager;
                    break;
                case 5:
                    driver = DriverType.PlayerEnemy;
                    break;
                case 6:
                    driver = DriverType.PlayerEnemy;
                    break;
                case 7:
                    driver = DriverType.PlayerEnemy;
                    break;
                default:

                    break;
            }
        }

      
        void OnEnable()
        {

            if (driver != DriverType.player) transform.position = new Vector3(transform.position.x, 0.85f, transform.position.z);
        }
        void Update()
        {
            if (driver == DriverType.player) Speed = GetComponentInParent<CarsMovement>().speed / 3.6F;
            else if (driver == DriverType.PlayerEnemy)
            {
                if (!isChanging)
                {

                    RaycastHit hit;
                    Vector3 rearRightDir = (-transform.forward + (transform.right * 0.6f)).normalized;
                    Vector3 rearLeftDir = (-transform.forward - (transform.right * 0.6f)).normalized;

                    Vector3 startPos = transform.position - transform.forward*HitSpeed;
                    float rearCheckDistance = 7.5f;

                    // Scene ekranında 30 derecelik dar açıyı test etmek için çizgiler
                    Debug.DrawRay(startPos, rearRightDir * rearCheckDistance, Color.yellow, 2f);
                    Debug.DrawRay(startPos, rearLeftDir * rearCheckDistance, Color.magenta, 2f);
                    if (Physics.Raycast(startPos, rearRightDir, out hit, rearCheckDistance, layer))
                    {
                        oldPos = transform.position.x;
                        if (hit.collider.gameObject.CompareTag("Collider") || hit.collider.gameObject.CompareTag("Player"))
                        {
                            RaycastHit hit1;
                            if (!Physics.Raycast(transform.position, transform.right, out hit1, 5, layer))
                            {

                                newPos = oldPos + 4;
                                speed2 = Speed;
                                Speed *= 1.2f;
                                isChanging = true;
                                Body.MoveRotation(Quaternion.Euler(0, +15, 0));
                                StartCoroutine(Rotate1());
                                driver = DriverType.LineChnager;
                            }
                            else
                            {
                                if (hit1.collider.gameObject.CompareTag("Collider") || hit1.collider.gameObject.CompareTag("Player"))
                                {
                                    newPos = oldPos + 4;
                                    speed2 = Speed;
                                    Speed *= 1.2f;
                                    isChanging = true;
                                    Body.MoveRotation(Quaternion.Euler(0, +15, 0));
                                    StartCoroutine(Rotate1());
                                    driver = DriverType.LineChnager;
                                }
                            }
                        }
                    }

                    // Arka Sol Çapraz Kontrolü
                    if (Physics.Raycast(startPos, rearLeftDir, out hit, rearCheckDistance, layer))
                    {
                        RaycastHit hit1;
                        if (!Physics.Raycast(transform.position, -transform.right, out hit1, 5, layer))
                        {

                            newPos = oldPos - 4;
                            speed2 = Speed;
                            Speed *= 0.8f;
                            isChanging = true;
                            Body.MoveRotation(Quaternion.Euler(0, -15, 0));
                            StartCoroutine(Rotate2());
                            driver = DriverType.LineChnager;
                        }
                        else
                        {
                            if (hit1.collider.gameObject.CompareTag("Collider") || hit1.collider.gameObject.CompareTag("Player"))
                            {
                                newPos = oldPos - 4;
                                speed2 = Speed;
                                Speed *= 1.8f;
                                isChanging = true;
                                driver = DriverType.LineChnager;
                                Body.MoveRotation(Quaternion.Euler(0, -15, 0));
                                StartCoroutine(Rotate2());
                            }
                        }
                      
                    }
                }
            }
            else if (!isChanging)
            {
                RaycastHit hit;
                if (Physics.Raycast(transform.position, transform.forward, out hit, 10, layer))
                {
                    float s = hit.collider.GetComponent<TrafficVehicle>().Speed;
                    if (driver == DriverType.Slower)
                    {
                        if (s < Speed)
                        {
                            Speed = s;
                        }
                    }
                    else if (driver == DriverType.LineChnager)
                    {
                        if (s < Speed)
                        {

                            oldPos = transform.position.x;
                            if (ChechRight())
                            {
                                isChanging = true;
                                StartCoroutine(waitforLineChange());
                            }

                        }
                    }
                    else if (driver == DriverType.Hitter)
                    {

                        if (!isHit)
                        {
                            float mS = 0;
                            if (hit.collider.gameObject.CompareTag("Collider") || hit.collider.gameObject.CompareTag("Player"))
                            {
                                mS = hit.collider.GetComponentInParent<Stats>().maxSpeed;
                                if (mS > mS / 2)
                                {
                                    speed2 = Speed;
                                    Speed = mS - mS / 3;
                                }
                            }
                            else
                            {

                                if (s < Speed)
                                {
                                    speed2 = Speed;
                                    Speed = s;
                                    StartCoroutine(GoingBack());
                                }
                            }
                        }
                        else if (!isGoingBack)
                        {
                            Speed *= -1;
                            isGoingBack = true;
                            StartCoroutine(GoingBack());
                        }

                    }


                }

            }

        }
        bool isGoingBack;
        void OnCollisionEnter(Collision collision)
        {
            if(driver==DriverType.Hitter)
            {
                 if (collision.gameObject.CompareTag("Collider") || collision.gameObject.CompareTag("Player"))
            {
                Speed = 0f;
                isHit = true;
                StartCoroutine(WaitHit());

            }
            }
           
        }
        IEnumerator WaitHit()
        {
            yield return new WaitForSeconds(1);
           isGoingBack = false;
        }
         IEnumerator GoingBack()
        {
            yield return new WaitForSeconds(10);
            isHit = false;
            Speed = speed2;
            isGoingBack = false;
        }
        IEnumerator waitforLineChange()
        {
            while (ChechRight())
            {
                yield return new WaitForSeconds(1);
            }
            isChanging = false;
        }


        public bool ChechRight()
        {
            RaycastHit hit1;
            if (Physics.Raycast(transform.position, transform.right, out hit1, 5, layer))
            {

                return ChechLeft();


            }
            else
            {
                newPos = oldPos + 4;
                speed2 = Speed;
                Speed *= 0.8f;

                Body.MoveRotation(Quaternion.Euler(0, 15, 0));
                StartCoroutine(Rotate1());
                return false;
            }
        }
        public bool ChechLeft()
        {
            RaycastHit hit;
            if (Physics.Raycast(transform.position, -transform.right, out hit, 5, layer))
            {
                return true;
            }
            else
            {

                newPos = oldPos - 4;
                speed2 = Speed;
                Speed *= 0.8f;

                Body.MoveRotation(Quaternion.Euler(0, -15, 0));
                StartCoroutine(Rotate2());
                return false;
            }
        }
        float speed2;
        IEnumerator Rotate1()
        {
            isChanging = true;
            while (transform.position.x <= newPos)
            {
                yield return null;

            }
            isChanging = false;
            Speed = speed2;
            Body.rotation = Quaternion.identity;
            transform.position = new Vector3(newPos, transform.position.y, transform.position.z);
        }
        IEnumerator Rotate2()
        {
             isChanging = true;
            while (transform.position.x >= newPos)
            {
                yield return null;

            }
            isChanging = false;
            Speed = speed2;
            Body.rotation = Quaternion.identity;
            transform.position = new Vector3(newPos, transform.position.y, transform.position.z);
        }

        public void Advance(float dt) => Body.MovePosition(Body.position + transform.forward * (Speed * dt));
        public void Shift(float distance) => Body.position -= Vector3.forward * distance;
    }
}