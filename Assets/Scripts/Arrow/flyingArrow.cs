using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class flyingArrow : MonoBehaviour
{

    Rigidbody2D rb;
    private float timer = 0f;
    private float waitTime = 4f;
    GameObject arrow;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
       // transform.localEulerAngles = new Vector3(0f, -90f, 0f);
    }

    // Update is called once per frame
    void Update()
    {
        float angle = Mathf.Atan2(rb.velocity.y, rb.velocity.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward) * Quaternion.Euler(0, 90, 0);

        arrow = GameObject.FindGameObjectWithTag("Arrow");
        timer += Time.deltaTime;
        if(timer > waitTime)
        {
            Destroy(arrow);
            timer = 0;
        }
    }
}
