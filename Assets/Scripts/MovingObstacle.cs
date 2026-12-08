using Unity.VisualScripting;
using UnityEngine;

public class MovingObstacle : MonoBehaviour
{

    public float speed = 2f;
    public float distance = 5f;

    private Vector3 startPostion;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPostion = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float newY = startPostion.y + Mathf.Sin(Time.time * speed) * distance;
        transform.position = new Vector3(startPostion.x, newY, startPostion.z);
    }
}
