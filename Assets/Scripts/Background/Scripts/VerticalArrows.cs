using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VerticalArrows : MonoBehaviour
{
    //public Variables
    public GameObject AttackArrow;
    public float launchForce;
    public Transform[] shotPoints;

    //private Variables
    private float timer = 0.0f;

    //Object Variables
    Vector2 direction;

    // Start is called before the first frame update
    void Start()
    {
        direction = new Vector2(0, -1);
    }

    // Update is called once per frame
    void Update()
    {
        //Attack with AttackArrow
        timer += Time.deltaTime;
        if (timer > 2)
        {
            Shoot(Random.Range(0,6));
            timer = 0;
        }
    }

    void Shoot(int n)
    {
        for (int i = 0; i < n; i++)
        {
            GameObject newAttackArrow = Instantiate(AttackArrow, shotPoints[i].position, shotPoints[i].rotation);
            newAttackArrow.GetComponent<Rigidbody2D>().velocity = (direction * launchForce);
        }
    }
}
