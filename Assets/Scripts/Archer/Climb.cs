using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Climb : MonoBehaviour
{
    //Public Variables
    public Animator animator = archer_animations.animator;
    public GameObject RClavicle;
    public GameObject LClavicle;

    //Private Variables
    private float climbspeed = 4f;
    private float turnspeed = 20f;
    public static bool isclimbing = false;
    private Vector3 initialPosition_R;
    private Vector3 initialPosition_L;

    //Object Variables
    Rigidbody2D rigidbody;
    Collider2D collider;

    // Start is called before the first frame update
    void Start()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        collider = GetComponent<Collider2D>();
        initialPosition_R = RClavicle.transform.localPosition;
        initialPosition_L = LClavicle.transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKey(KeyCode.W) && isclimbing)
        {
            if (transform.eulerAngles.y != 0)
            {
                transform.rotation = Quaternion.Euler(0, 0, 0);
            }
            if (transform.eulerAngles.y == 0)
            {
                //Mask RClavicle and LClavicle from animation
                LClavicle.transform.localPosition = new Vector3(LClavicle.transform.localPosition.x, LClavicle.transform.localPosition.y, 5);
                RClavicle.transform.localPosition = new Vector3(RClavicle.transform.localPosition.x, RClavicle.transform.localPosition.y, 5);

                //Set climbing animation
                archer_animations.setAnimator("climbing");
            }
            rigidbody.velocity = new Vector2(0, climbspeed);

        }

        if (Input.GetKeyUp(KeyCode.W))
        {
            if (transform.eulerAngles.y == 0)
            {
                //Mask RClavicle and LClavicle from animation
                LClavicle.transform.localPosition = new Vector3(initialPosition_L.x, initialPosition_L.y, initialPosition_L.z);
                RClavicle.transform.localPosition = new Vector3(initialPosition_R.x, initialPosition_R.y, initialPosition_R.z);

                //Set climbing animation
                archer_animations.setAnimator("climbing");
            }
            rigidbody.velocity = new Vector2(0, 0);
        }


        if (Input.GetKey(KeyCode.S) && isclimbing)
        {
            if (transform.eulerAngles.y != 0)
            {
                transform.rotation = Quaternion.Euler(0, 0, 0);
            }
            if (transform.eulerAngles.y == 0)
            {
                //Mask RClavicle and LClavicle from animation
                LClavicle.transform.localPosition = new Vector3(LClavicle.transform.localPosition.x, LClavicle.transform.localPosition.y, 5);
                RClavicle.transform.localPosition = new Vector3(RClavicle.transform.localPosition.x, RClavicle.transform.localPosition.y, 5);

                //Set climbing animation
                archer_animations.setAnimator("climbing");
            }
            rigidbody.velocity = new Vector2(0, -climbspeed);
        }

        if (Input.GetKeyUp(KeyCode.S))
        {
            if (transform.eulerAngles.y == 0)
            {
                //Mask RClavicle and LClavicle from animation
                LClavicle.transform.localPosition = new Vector3(initialPosition_L.x, initialPosition_L.y, initialPosition_L.z);
                RClavicle.transform.localPosition = new Vector3(initialPosition_R.x, initialPosition_R.y, initialPosition_R.z);

                //Set climbing animation
                archer_animations.setAnimator("climbing");
            }
            rigidbody.velocity = new Vector2(0, 0);
        }
    }

    private void OnTriggerStay2D(Collider2D collider2D)
    {
        if (collider2D.tag == "Climb")
        {
            //Archer can climb
            rigidbody.gravityScale = 0;
            isclimbing = true;
        }

    }

    private void OnTriggerExit2D(Collider2D collider2D)
    {
        if (collider2D.tag == "Climb")
        {
            archer_animations.restoreAnimator("climbing");
            rigidbody.gravityScale = 1;
            isclimbing = false;

            //Mask RClavicle and LClavicle from animation
            LClavicle.transform.localPosition = new Vector3(initialPosition_L.x, initialPosition_L.y , initialPosition_L.z);
            RClavicle.transform.localPosition = new Vector3(initialPosition_R.x, initialPosition_R.y, initialPosition_R.z);
        }
    }

}
