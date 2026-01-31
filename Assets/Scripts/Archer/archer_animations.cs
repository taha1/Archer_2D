using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class archer_animations : MonoBehaviour
{
    
    public static Animator animator;

    //Dictionary<string,bool> aniList = new Dictionary<string, bool>();
    //aniList.Add("idle",true);




    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();

        animator.SetBool("idle",true);
        animator.SetBool("walk", false);
        animator.SetBool("jump", false);
        animator.SetBool("run", false);
        animator.SetBool("Sniping", false);
        animator.SetBool("Damage_Weak", false);
        animator.SetBool("Death", false);
        animator.SetBool("climbing", false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public static void setAnimator(string action){
        animator.SetBool("idle", false);
        animator.SetBool("walk", false);
        animator.SetBool("run", false);
        animator.SetBool("jump", false);
        animator.SetBool("Sniping", false);
        animator.SetBool("Damage_Weak", false);
        animator.SetBool("Death", false);
        animator.SetBool("climbing", false);
        animator.SetBool(action,true);
    }


    public static void restoreAnimator(string action){
        animator.SetBool(action,false);
        animator.SetBool("idle",true);
        animator.SetBool("walk", false);
        animator.SetBool("run", false);
        animator.SetBool("jump", false);
        animator.SetBool("Sniping", false);
        animator.SetBool("Damage_Weak", false);
        animator.SetBool("Death", false);
        animator.SetBool("climbing", false);
    }




}
