using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpDown : MonoBehaviour
{
    //Private Variables
    private float waitTime_1 = 3f;
    private float waitTime_2 = 6f;
    private float timer = 0.0f;
    private float speed = 5f;
    //private Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {
       // rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //Moving right and left
        timer += Time.deltaTime;
        if (timer <= waitTime_1)
        {
            transform.position += Time.deltaTime * speed * Vector3.up;
           // rb.velocity = new Vector2(0, speed);
        }
        if (timer > waitTime_1 && timer <= waitTime_2)
        {
            transform.position += Time.deltaTime * speed * Vector3.down;
          //  rb.velocity = new Vector2(0, -speed);
        }
        if (timer > waitTime_2)
        {
            timer = 0;
        }
    }
}