using UnityEngine;
using UnityEngine.InputSystem;

public class Lander : MonoBehaviour
{
    //defining the gameobject
    private Rigidbody2D landerRigidbody2D;


    //just runs once, is independent from frame rate. my frame rate is around 20 to 30fps
    private void Awake()
    {
        landerRigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (Keyboard.current.upArrowKey.isPressed)
        {
            float force = 700f;
            landerRigidbody2D.AddForce(force * transform.up * Time.deltaTime);
        }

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
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
