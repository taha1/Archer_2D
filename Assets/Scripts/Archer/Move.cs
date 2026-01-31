using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class Move : MonoBehaviour
{
    
    public Animator animator = archer_animations.animator;

    private float movespeed = 3f;
    private float turnspeed = 20f;

    private float pressTimeD;
    private float pressTimeA;
    private float releaseTimeD = .0f;
    private float releaseTimeA = .0f;

    private bool _goleft => Input.GetKey(KeyCode.A);
    private bool _shouldturnleft => transform.eulerAngles.y != 220;
    private bool _cangoleft => transform.eulerAngles.y == 220;

    private bool _goright => Input.GetKey(KeyCode.D);
    private bool _shouldturnright => transform.eulerAngles.y != 140;
    private bool _cangoright => transform.eulerAngles.y == 140;

    public bool nopress => !Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D) && !Input.GetMouseButtonDown(0);

    public Transform groundCheckPoint;
    public float groundCheckRadius;
    public LayerMask groundLayer;

    //Private Variables
    private bool isOnGround;

    Rigidbody2D rb;

    //public AudioSource WalkAudio;

    //public AudioSource runAudio;

    // Start is called before the first frame update
    void Start()
    {
        rb =  GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
       
        /* if(nopress){
               archer_animations.setAnimator("idle");
           } */
        if (GameManager.IsInputEnabled )
        {

            walkleft();

            walkright();

            runright();

            runleft();
        }
    }

    private void FixedUpdate(){
        isOnGround = Physics2D.OverlapCircle(groundCheckPoint.position, groundCheckRadius, groundLayer);
    }

    void walkleft(){
        if(!doubleA()){
             //WalkAudio.Play();
            if(_goleft){
                if(isOnGround){
                    archer_animations.setAnimator("walk");
                    animator.SetBool("run",false);
                }else{
                    archer_animations.setAnimator("jump");
                }
                
                if( _shouldturnleft ){
                    transform.Rotate(Time.deltaTime * turnspeed * new Vector3(0,30,0));
                    if( 220-transform.eulerAngles.y < 5){
                        transform.Rotate(0,220-transform.eulerAngles.y,0);
                    }
                }
                if(_cangoleft){
                   
                    transform.position += Time.deltaTime * movespeed * Vector3.left;
                }
            }

            if(Input.GetKeyUp(KeyCode.A)){
                archer_animations.restoreAnimator("walk");
                animator.SetBool("run",false);
            }

        }
    }

    void walkright(){
        if(!doubleD()){
            //WalkAudio.Play();
            if(_goright){
                if(isOnGround){
                    archer_animations.setAnimator("walk");
                    animator.SetBool("run",false);
                }else{
                    archer_animations.setAnimator("jump");
                }

                if( _shouldturnright ){
                    transform.Rotate(Time.deltaTime * turnspeed * new Vector3(0,-30,0));
                    if( transform.eulerAngles.y - 140 < 5){
                        transform.Rotate(0,-(transform.eulerAngles.y - 140),0);
                    }
                }
                if(_cangoright){
                    
                    transform.position += Time.deltaTime * movespeed * Vector3.right;
                }
            }

            if(Input.GetKeyUp(KeyCode.D)){
                archer_animations.restoreAnimator("walk");
                animator.SetBool("run",false);
            }

        }
    }

    void runleft(){
        if(doubleA()){
            //runAudio.Play();
            if(_goleft){
                if(isOnGround){
                    archer_animations.setAnimator("run");
                    animator.SetBool("walk",false);
                }else{
                    archer_animations.setAnimator("jump");
                }
                
                if( _shouldturnleft ){
                    transform.Rotate(Time.deltaTime * turnspeed * new Vector3(0,30,0));
                    if( 220-transform.eulerAngles.y < 5){
                        transform.Rotate(0,220-transform.eulerAngles.y,0);
                    }
                }
                if(_cangoleft){
                   
                    transform.position += Time.deltaTime * 2 * movespeed * Vector3.left;
                    releaseTimeA = Time.time;
                }
            }

            if(Input.GetKeyUp(KeyCode.A)){
                archer_animations.restoreAnimator("run");
                animator.SetBool("walk",false);
            }

        }
    }

    void runright(){
        if(doubleD()){
            //runAudio.Play();
            if(_goright){
                if(isOnGround){
                    archer_animations.setAnimator("run");
                    animator.SetBool("walk",false);
                }else{
                    archer_animations.setAnimator("jump");
                }
                
                if( _shouldturnright ){
                    transform.Rotate(Time.deltaTime * turnspeed * new Vector3(0,-30,0));
                    if( transform.eulerAngles.y - 140 < 5){
                        transform.Rotate(0,-(transform.eulerAngles.y - 140),0);
                    }
                }
                if(_cangoright){
                    
                    transform.position += Time.deltaTime * 2 * movespeed * Vector3.right;
                    releaseTimeD = Time.time;
                }
            }

            if(Input.GetKeyUp(KeyCode.D)){
                archer_animations.restoreAnimator("run");
                animator.SetBool("walk",false);
            }

        }   
    }

    private bool doubleD(){
        pressTimeD = Time.time;
        if(Input.GetKeyUp(KeyCode.D)){
            releaseTimeD = Time.time;
        }
        if( pressTimeD - releaseTimeD < 0.5  ){
            return true;
        }
        return false;
    }

    private bool doubleA(){
        pressTimeA = Time.time;
        if(Input.GetKeyUp(KeyCode.A)){
            releaseTimeA = Time.time;
        }
        if( pressTimeA - releaseTimeA < 0.5  ){
            return true;
        }
        return false;
    }




}
