using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RingMotionLeft : MonoBehaviour
{
    //Public Variables
    public float Offsetx;
    public float Offsety;

    //Private Variables
    private float turnspeed = 3f;
    private float timeCounter = 0;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Circular motion of Ghost
        timeCounter += Time.deltaTime * turnspeed;
        float x = 3 * Mathf.Cos(timeCounter) + Offsetx;
        float y = 3 * Mathf.Sin(timeCounter) + Offsety;
        float z = 0;
        transform.position = new Vector3(x, y, z);
    }
}
