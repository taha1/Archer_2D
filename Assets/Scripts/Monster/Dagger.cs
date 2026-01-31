using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dagger : MonoBehaviour
{

    //private Variables
    private float turnspeed = 20f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
      transform.Rotate(Time.deltaTime * turnspeed * new Vector3(0, 0, 30));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {

        //Attack if player touch me
        if (other.tag == "Cat")
        {
            archer_animations.setAnimator("Damage_Weak");
            Destroy(this);
        }
    }
}
