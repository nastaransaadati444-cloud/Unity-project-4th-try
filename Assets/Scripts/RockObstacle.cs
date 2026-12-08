using UnityEngine;
using System.Collections;


public class RockObstacle : MonoBehaviour
{

    public float speed = 5;
    public float accelaration = 10;
    public float turn = 7;


    public float turnDistance = 1;

    public Vector3 pointA;
    public Vector3 pointB;

    public bool goingToB = true;

    private float curSpeed;
    private Vector3 wanted;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (goingToB)
        {
            wanted = pointB;
            if((pointB - transform.position).sqrMagnitude < turnDistance * turnDistance)
            {
                goingToB = false;
                curSpeed = 0;
            }
        }
        else
        {
            wanted = pointA;
            if ((pointA - transform.position).sqrMagnitude < turnDistance * turnDistance)
            {
                goingToB = (true);
                curSpeed = 0;
            }
        }

        curSpeed = Mathf.Min(curSpeed + accelaration * Time.deltaTime, speed);
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(wanted - transform.position), turn * Time.deltaTime);
        transform.Translate(0, 0, curSpeed * Time.deltaTime);
    }
}
