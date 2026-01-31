using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DemonBoss : MonoBehaviour
{

    //Public Variables
    public Animator animator = archer_animations.animator;
    public float launchForce1;
    public float launchForce2;
    public Transform shotPoint1;
    public Transform shotPoint2;
    public GameObject fireball1;
    public GameObject fireball2;
    public GameObject power;

    //Private Variables
    private GameObject arrow;
    private GameObject archer;
    private float distance;
    private float distance2 = 0;
    private float speed = 3f;
    private float speed2 = 5f;
    private float jumpspeed = 5f;
    private int counter = 0;
    private float timer = 0;

    //Object Variables
    Vector2 initialPosition;
    Vector2 direction1;
    Vector2 direction2;
    Vector3 direction3;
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

        //Compute distance between Arrow and Cyclope
        arrow = GameObject.FindGameObjectWithTag("Arrow");

        if (arrow != null)
        {
            distance2 = transform.position.x - arrow.transform.position.x;
        }
        else
        {
            //Follow archer
            Follow();

            //Default distance between cyclope and Arrow
            distance2 = 0;
        }

        //Escape form arrow when archer shoots
        if (distance2 > -7 && distance2 < 0)
        {
            transform.position += Time.deltaTime * speed2 * Vector3.left;
            transform.localScale = new Vector3(2.8487f, 2.8487f, 2.8487f);
        }
        if (distance2 < 7 && distance2 > 0)
        {
            transform.position += Time.deltaTime * speed2 * Vector3.right;
            transform.localScale = new Vector3(-2.8487f, 2.8487f, 2.8487f);
        }

        //Attack with FireBall
        timer += Time.deltaTime;
        if (timer > 0.3)
        {
            Shoot();
            timer = 0;
        }

        //Cyclope must not go underground
        if (transform.position.y < initialPosition.y)
        {
            transform.position = new Vector3(transform.position.x, initialPosition.y, transform.position.z);
        }
    }

    private void Follow()
    {

        //Compute distance between Rat and Archer
        distance = transform.position.x - archer.transform.position.x;

        //Moving right and left
        //Follow Archer when distance less than 8
        if (distance > -17 && distance < 0)
        {
            // transform.position += Time.deltaTime * speed * Vector3.right;
            direction1 = new Vector2(1, 1);
            direction3 = new Vector3(1, 0);
            transform.localScale = new Vector3(-2.8487f, 2.8487f, 2.8487f);

        }
        if (distance < 17 && distance > 0)
        {
            //  transform.position += Time.deltaTime * speed * Vector3.left;
            direction1 = new Vector2(-1, 1);
            direction3 = new Vector3(-1, 0);
            transform.localScale = new Vector3(2.8487f, 2.8487f, 2.8487f);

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
            //Destroy(GameObject.FindGameObjectWithTag("Arrow"));
            rb.velocity = new Vector2(rb.velocity.x, jumpspeed);
            counter++;
            ma.Hurt();
        }

        //Die after three Hits
        if (counter == 15)
        {
            Power();
            Destroy(gameObject);
            ma.Die();
        }
    }

    void Shoot()
    {
        GameObject newFireBall1 = Instantiate(fireball1, shotPoint1.position, shotPoint1.rotation);
        newFireBall1.GetComponent<Rigidbody2D>().velocity = (direction1 * launchForce1);

        GameObject newFireBall2 = Instantiate(fireball2, shotPoint2.position, shotPoint2.rotation);
        newFireBall2.GetComponent<Rigidbody2D>().velocity = (direction3 * launchForce1);
    }

    void Power()
    {
        GameObject newPower = Instantiate(power, shotPoint1.position, shotPoint1.rotation);
        newPower.GetComponent<Rigidbody2D>().velocity = (direction2 * launchForce2);
    }
}
