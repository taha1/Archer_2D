using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonMove : MonoBehaviour
{

    //public Variables
    public GameObject dagger;
    public GameObject power;
    public float launchForce1;
    public float launchForce2;
    public Transform shotPoint;
    //public Animator animator = archer_animations.animator;

    //private Variables
    private float waitTime_1 = 5f;
    private float waitTime_2 = 10f;
    private float timer_1 = 0.0f;
    private float timer_2 = 0.0f;
    private float speed = 2.5f;
    private float jumpspeed = 5f;
    private float turnspeed = 20f;
    private int counter = 0;

    //Object Variables
    Vector2 initialPosition;
    Vector2 direction1;
    Vector2 direction2;
    MonsterAnimation ma;
    Rigidbody2D rb;
    SpriteRenderer rend;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ma = GetComponent<MonsterAnimation>();
        rend = GetComponent<SpriteRenderer>();
        initialPosition = transform.position;
        direction1 = new Vector2(-1, 1);
        direction2 = new Vector2(1, 1);
    }

    // Update is called once per frame
    void Update()
    {
        //Moving right and left
        //Turning right and left
        timer_1 += Time.deltaTime;
        if (timer_1 < waitTime_1)
        {
            transform.position += Time.deltaTime * speed * Vector3.right;
            transform.localScale = new Vector3(-1, 1, 1);
            direction1 = new Vector2(1, 1);
        }
        if (timer_1 > waitTime_1 && timer_1 < waitTime_2)
        {
            transform.position += Time.deltaTime * speed * Vector3.left;
            transform.localScale = new Vector3(1, 1, 1);
            direction1 = new Vector2(-1, 1);
        }
        if (timer_1 > waitTime_2)
        {
            timer_1 = 0;
        }

        //SKeleton must not fall underground
        if (transform.position.y < initialPosition.y)
        {
            transform.position = new Vector3(transform.position.x, initialPosition.y, transform.position.z);
        }


        //Attack with dagger
        timer_2 += Time.deltaTime;
        if (timer_2 > 2)
        {
            Shoot();
            timer_2 = 0;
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
        // startFading();
         Destroy(gameObject);
         ma.Die();
        }
    }

    void Shoot()
    {
        GameObject newDagger = Instantiate(dagger, shotPoint.position, shotPoint.rotation);
        newDagger.GetComponent<Rigidbody2D>().velocity = (direction1 * launchForce1);
    }

    void Power()
    {
        GameObject newPower = Instantiate(power, shotPoint.position, shotPoint.rotation);
        newPower.GetComponent<Rigidbody2D>().velocity = (direction2 * launchForce2);
    }

    IEnumerator FadeOut()
    {
        for (float f = 1f; f >= -0.05f; f -= 0.05f)
        {
            Color c = rend.material.color;
            c.a = f;
            rend.material.color = c;
            yield return new WaitForSeconds(0.05f);
        }
    }

    public void startFading()
    {
        StartCoroutine("FadeOut");
    }
}
