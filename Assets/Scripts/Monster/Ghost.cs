using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ghost : MonoBehaviour
{
    //Public Variables
    public GameObject power;
    public float launchForce2;
    public Transform shotPoint;
    public float Offsetx;
    public float Offsety;

    //Private Variables
    private float turnspeed = -3f;
    private float timeCounter = 0;
    private float counter = 0;

    //Object Variables
    Vector2 direction2;
    MonsterAnimation ma;
    GameObject movingBrick;

    // Start is called before the first frame update
    void Start()
    {
        ma = GetComponent<MonsterAnimation>();
        movingBrick = GameObject.FindGameObjectWithTag("movingBrick");
        direction2 = new Vector2(1, 1);
    }

    // Update is called once per frame
    void Update()
    {
        //Circular motion of Ghost
            timeCounter += Time.deltaTime * turnspeed;
            float x = 3 * Mathf.Cos(timeCounter) + Offsetx;
            float y = 3 * Mathf.Sin(timeCounter) + Offsety;
            transform.position = new Vector3(x, y , -1.2f);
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
            counter++;
            ma.Hurt();
        }

        //Die after three Hits
        if (counter == 3)
        {
            Power();
            if(movingBrick != null)
            movingBrick.transform.position = new Vector2(movingBrick.transform.position.x, movingBrick.transform.position.y + 5);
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
