using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class _jump : MonoBehaviour
{

    //Public Variables
    public Animator animator = archer_animations.animator;

    public Transform groundCheckPoint;
    public float groundCheckRadius;
    public LayerMask groundLayer;

    //Private Variables
    private bool isOnGround;
    private float pressTime;
    Rigidbody2D rb;
    private float jumpspeed = 7f;

    private bool jumpPressed;
    public float jumpcount = 2;

    // Start is called before the first frame update
    void Start()
    {
        rb =  GetComponent<Rigidbody2D>();
        
    }

    // Update is called once per frame
    void Update()
    {
        //Check wether archer is on ground or not
        
        if(Input.GetKeyDown(KeyCode.Space)){
            jumpPressed = true;
        }
    }

    private void FixedUpdate(){
        isOnGround = Physics2D.OverlapCircle(groundCheckPoint.position, groundCheckRadius, groundLayer);
        jump();
        switchAnimation();
    }

    void jump(){
        /*
        pressTime = Time.time;
        if(Input.GetKey(KeyCode.Space) && isOnGround)
        {
                archer_animations.setAnimator("jump");
                rb.velocity = new Vector2(rb.velocity.x, jumpspeed);
            
        } */
        if(isOnGround){
            jumpcount = 2;
        }
        if(jumpPressed && isOnGround){
            rb.velocity = new Vector2(rb.velocity.x, jumpspeed);
            jumpcount = 1;
            jumpPressed = false;
        }
        
        else if(jumpPressed && jumpcount>0 && !isOnGround){
            rb.velocity = new Vector2(rb.velocity.x, jumpspeed);
            jumpcount = 0;
            jumpPressed = false;
        }
    }

    void switchAnimation(){
        if(isOnGround){
            animator.SetBool("jump",false);
            animator.SetBool("idle",true);
        }
        else if(rb.velocity.y != 0){
            animator.SetBool("jump",true);
            animator.SetBool("idle",false);
            animator.SetBool("run",false);
            animator.SetBool("walk",false);
        }
        
    }
}
