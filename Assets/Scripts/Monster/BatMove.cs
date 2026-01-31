using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BatMove : MonoBehaviour
{   //public Variables
    public GameObject power;
    public float launchForce;
    public Transform shotPoint;

    //private Variables
    private float waitTime = 0.5f;
    private float timer = 0.0f;
    private int counter = 0;

    //Object Variables
    Vector2 initialPosition;
    Vector2 direction;
    Rigidbody2D rb;
    MonsterAnimation ma;


    // Start is called before the first frame update
    void Start()
    {
         rb = GetComponent<Rigidbody2D>();
        ma = GetComponent<MonsterAnimation>();
        initialPosition = transform.position;
        direction = new Vector2(1, 1);
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > waitTime)
        {
            rb.velocity = RandomVector(-2f, 2f);
            timer = 0;
        }

        //Restrain Bat within 4cm Range
        if(transform.position.x > (initialPosition.x +8))
        {
            transform.position = new Vector3(initialPosition.x +8, initialPosition.y, transform.position.z);
        }

        if(transform.position.x < (initialPosition.x - 8))
        {
            transform.position = new Vector3(initialPosition.x - 8, initialPosition.y, transform.position.z);
        }

        if (transform.position.y < (initialPosition.y - 1))
        {
            transform.position = new Vector3(initialPosition.x, initialPosition.y -1, transform.position.z);
        }

        if (transform.position.y > (initialPosition.y + 1))
        {
            transform.position = new Vector3(initialPosition.x, initialPosition.y +1, transform.position.z);
        }

    }

    private Vector2 RandomVector(float min, float max)
    {
        var x = Random.Range(min, max);
        var y = Random.Range(min, max);
        return new Vector3(x, y);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //Damage from Hit with Arrow
        if(other.tag == "Arrow")
        {
            GameObject.FindGameObjectWithTag("Arrow").SetActive(false);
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

    void Power()
    {
        GameObject newPower = Instantiate(power, shotPoint.position, shotPoint.rotation);
        newPower.GetComponent<Rigidbody2D>().velocity = (direction * launchForce);
    }
}
