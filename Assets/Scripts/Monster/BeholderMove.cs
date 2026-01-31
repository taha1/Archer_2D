using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeholderMove : MonoBehaviour
{
    // Start is called before the first frame update
    //Public Variables
    public Animator animator = archer_animations.animator;
    public float launchForce1;
    public float launchForce2;
    public Transform shotPoints1;
    public Transform shotPoints2;
    public Transform shotPoints3;
    public Transform shotPoint;
    public GameObject Eye;
    public GameObject power;

    //Private Variables
    private GameObject archer;
    //private GameObject[] newEyes;
    private float waitTime = 3f;
    private float timer = 0.0f;
    private float distance;
    private float speed = 3.5f;
    private float jumpspeed = 5f;
    private int counter = 0;

    //Object Variables
    Vector2 initialPosition;
    Vector2 direction1;
    Vector2 direction2;
    MonsterAnimation ma;
    Rigidbody2D rb;


    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ma = GetComponent<MonsterAnimation>();
        initialPosition = transform.position;
        direction2 = new Vector2(1, 1);
        archer = GameObject.FindGameObjectWithTag("Cat");
    }

    // Update is called once per frame
    void Update()
    {
        //Time counter
        timer += Time.deltaTime;

        //Compute distance between Rat and Archer
        distance = transform.position.x - archer.transform.position.x;

        //Moving right and left
        //Follow Archer when distance less than 8
        if (distance > -10 && distance < 0)
        {
         //   transform.position += Time.deltaTime * speed * Vector3.right;
            transform.localScale = new Vector3(-1, 1, 1);
            direction1 = new Vector2(1, 1);
            if (timer > waitTime)
            {
                Shoot();
                timer = 0;
            }
        }
        if (distance < 10 && distance > 0)
        {
         //   transform.position += Time.deltaTime * speed * Vector3.left;
            transform.localScale = new Vector3(1, 1, 1);
            direction1 = new Vector2(-1, 1);
            if (timer > waitTime)
            {
                Shoot();
                timer = 0;
            }
        }

        //Beholder must not go underground
        if (transform.position.y < initialPosition.y)
        {
            transform.position = new Vector3(transform.position.x, initialPosition.y, transform.position.z);
        }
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
            rb.velocity = new Vector2(rb.velocity.x, jumpspeed);
            counter++;
            ma.Hurt();
        }

        //Die after three Hits
        if (counter == 3)
        {
            Power();
            Destroy(gameObject);
            ma.Die();
        }
    }

    void Shoot()
    {
        //Shoot eye1
        GameObject newEyes1 = Instantiate(Eye, shotPoints1.position, shotPoints1.rotation);
        newEyes1.GetComponent<Rigidbody2D>().velocity = (direction1 * launchForce1);

        //Shoot eye2
        GameObject newEyes2 = Instantiate(Eye, shotPoints2.position, shotPoints2.rotation);
        newEyes2.GetComponent<Rigidbody2D>().velocity = (direction1 * launchForce1);

        //Shoot eye3
        GameObject newEyes3 = Instantiate(Eye, shotPoints3.position, shotPoints3.rotation);
        newEyes3.GetComponent<Rigidbody2D>().velocity = (direction1 * launchForce1);
    }

    void Power()
    {
        GameObject newPower = Instantiate(power, shotPoint.position, shotPoint.rotation);
        newPower.GetComponent<Rigidbody2D>().velocity = (direction2 * launchForce2);
    }
}
