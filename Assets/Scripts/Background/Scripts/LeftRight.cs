using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeftRight : MonoBehaviour
{
    //Private Variables
    private float waitTime_1 = 2f;
    private float waitTime_2 = 4f;
    private float timer = 0.0f;
    private float speed = 7f;
    private Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //Moving right and left
        timer += Time.deltaTime;
        if (timer <= waitTime_1)
        {
            transform.position += Time.deltaTime * speed * Vector3.right;
           // rb.velocity = new Vector2(speed, 0);
        }
        if (timer > waitTime_1 && timer <= waitTime_2)
        {
            transform.position += Time.deltaTime * speed * Vector3.left;
           //    rb.velocity = new Vector2(-speed, 0);
        }
        if (timer > waitTime_2)
        {
            timer = 0;
        }
    }
}
