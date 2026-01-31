using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieMove : MonoBehaviour
{
    //Public Variables
    public Animator animator = archer_animations.animator;
    public float launchForce2;
    public Transform shotPoint;
    public GameObject power;

    //Private Variables
    private float distance2 = 0;
    private float jumpspeed = 2.5f;
    private int counter = 0;

    //Object Variables
    Vector2 direction2;
    MonsterAnimation ma;
    Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ma = GetComponent<MonsterAnimation>();
        direction2 = new Vector2(1, 1);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {

        //Attack if player touch me
        if (other.tag == "Cat")
        {
            archer_animations.setAnimator("Damage_Weak");
        }

        //Damage from Hit with Arrow
        if (other.tag == "Arrow")
        {
            GameObject.FindGameObjectWithTag("Arrow").SetActive(false);
            //Destroy(GameObject.FindGameObjectWithTag("Arrow"));
            rb.velocity = new Vector2(rb.velocity.x, jumpspeed);
            counter++;
            ma.Hurt();
        }

        //Die after three Hits
        if (counter == 5)
        {
            Power();
            Destroy(gameObject);
            ma.Die();
        }
    }

    void Power()
    {
        GameObject newPower = Instantiate(power, shotPoint.position, shotPoint.rotation);
        newPower.GetComponent<Rigidbody2D>().velocity = (direction2 * launchForce2);
    }

}
