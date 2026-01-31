using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class shooting : MonoBehaviour
{
    public Animator animator = archer_animations.animator;
    private bool _cangoleft => transform.eulerAngles.y == 220;
    private bool _cangoright => transform.eulerAngles.y == 140;

    public AudioSource bowStringPull;

    public AudioSource shottingAudio;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //Sniping animation
        sniping();

    }


    void sniping(){
        if (Input.GetMouseButtonDown(0))
        {
            bowStringPull.Play();
            //Sniping in the right direction
            if (_cangoright)
                transform.eulerAngles = new Vector3(0f, 100f, 0f);

            //Sniping in the left direction
            if (_cangoleft)
                transform.eulerAngles = new Vector3(0f, 250f, 0f);

            //Set Sniping animation
            archer_animations.setAnimator("Sniping");
        }

        if (Input.GetMouseButton(0))
        {
            Vector2 bowPosition = transform.position;
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = mousePosition - bowPosition;
            transform.right = direction;

            if (direction.x > 0)
            {
                transform.eulerAngles = new Vector3(0f, 100f, 0f);
            }
            else
            {
                transform.eulerAngles = new Vector3(0f, 250f, 0f);
            }
        }

        if(Input.GetMouseButtonUp(0)){
            shottingAudio.Play();
        }
    }


}
