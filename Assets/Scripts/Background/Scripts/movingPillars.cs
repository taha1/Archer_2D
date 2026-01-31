using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movingPillars : MonoBehaviour
{
    //Private Variables
    private float waitTime_1 = 0.8f;
    private float waitTime_2 = 1.6f;
    private float timer = 0.0f;
    private float speed = 6f;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //Moving right and left
        if (timer <= waitTime_1)
        {
            transform.position += Time.deltaTime * speed * Vector3.up;

        }
        if (timer > waitTime_1 && timer < waitTime_2)
        {
            transform.position += Time.deltaTime * speed * Vector3.down;
        }
        if (timer >= waitTime_2)
        {
            timer = 0;
        }

        timer += Time.deltaTime;
    }
}