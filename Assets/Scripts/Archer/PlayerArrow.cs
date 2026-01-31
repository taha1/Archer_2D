using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerArrow : MonoBehaviour
{

    // Rigidbody2D rb;
    public bool nopress => !Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D) && !Input.GetMouseButtonDown(0);

    // Start is called before the first frame update
    void Start()
    {
      //  rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //   float angle = Mathf.Atan2(rb.velocity.y , rb.velocity.x) * Mathf.Rad2Deg;
        //  transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        //Set relative sniping arrow direction
        if (Input.GetMouseButtonDown(0))
        {
            transform.localEulerAngles = new Vector3(0f, -87f, 0f);
            transform.localPosition = new Vector3(-0.3f, 0.07f, 0.012f);
            transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);

        }

        //Set default relative arrow direction
        if (Input.GetMouseButtonUp(0))
        {
            transform.localEulerAngles = new Vector3(-3.752f, -13f, 0.269f);
            transform.localPosition = new Vector3(-0.113f, 0.07f, 0.012f);
            transform.localScale = new Vector3(1, 1, 1);
        }
    }
}
