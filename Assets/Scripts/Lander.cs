using UnityEngine;
using UnityEngine.InputSystem;


public class Lander : MonoBehaviour
{

    //defining the gameobject
    private Rigidbody2D landerRigidbody2D;


    //this is the Y-axis the player can't get out of
    [Header("Y-axis borders")]
    public float minY = -10f;
    public float maxY = 14f;

    //Fuel
    public float landerFuel = 200f;
    //the fuel works for 10 seconds 
    public float fuelTimeLimit = 100f;


    //just runs once, is independent from frame rate. my frame rate is around 20 to 30fps
    private void Awake()
    {
        landerRigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {

        //the force of going up
        if (Keyboard.current.upArrowKey.isPressed)
        {
            float force = 700f;
            landerRigidbody2D.AddForce(force * transform.up * Time.deltaTime);
        }
        //the turque, no force to go right and left
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            float TurnSpeed = +100;
            landerRigidbody2D.AddTorque(TurnSpeed * Time.deltaTime);
        }

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            float turnspeed = -100;
            landerRigidbody2D.AddTorque(turnspeed * Time.deltaTime);
        }

        

        //getting the current position of the lander 
        Vector2 currentPos = landerRigidbody2D.position; 

        //the y-axis borders 
        float clampedY = Mathf.Clamp(currentPos.y, minY, maxY);

        //giving the rigidbody2D a new position
        landerRigidbody2D.position = new Vector2 (currentPos.x, clampedY);

        //removing the "rocket effect" 
        if(currentPos.y >= maxY && landerRigidbody2D.linearVelocity.y > 0)
        {
            landerRigidbody2D.linearVelocity = new Vector2(landerRigidbody2D.linearVelocity.x, 0);
        }

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //only when the upArrow Key is pressed
        if (Keyboard.current.upArrowKey.isPressed && landerFuel > 0)
            {
               landerFuel -= fuelTimeLimit * Time.deltaTime;
                //deltatime is the problem I had all this time, because it's now based on the time passed 

                

                //to not get a negative value
                if(landerFuel < 0) 
                    landerFuel = 0;

                Debug.Log("Fuel is at" + landerFuel.ToString("F1"));

            }
            else if (!Keyboard.current.upArrowKey.isPressed)
            {
                landerRigidbody2D.linearVelocity = new Vector2(0, 0);
                Debug.Log("Fuel is at" + landerFuel.ToString("F1"));
            }
        }
        
    }
