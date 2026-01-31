using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RClavicle : MonoBehaviour
{

    public bool nopress => !Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D) && !Input.GetMouseButtonDown(0);
    public GameObject arrow;
    public float launchForce;
    public Transform shotPoint;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.IsInputEnabled)
        {

            if (Input.GetMouseButton(0))
            {
                Vector2 bowPosition = transform.position;
                Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Vector2 direction = mousePosition - bowPosition;
                transform.right = direction;

                //Get the Screen positions of the object
                Vector2 positionOnScreen = Camera.main.WorldToViewportPoint(transform.position);

                //Get the Screen position of the mouse
                Vector2 mouseOnScreen = (Vector2)Camera.main.ScreenToViewportPoint(Input.mousePosition);

                //Get the angle between the points
                float angle = AngleBetweenTwoPoints(positionOnScreen, mouseOnScreen);

                //Ta Daaa
                transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, angle));
            }

            //Shooting the Arrow
            if (Input.GetMouseButtonUp(0))
            {
                // Shoot();
                //Set default right clavicle direction
                transform.localEulerAngles = new Vector3(85.453f, -16.526f, 151.849f);
            }
        }
    }

    float AngleBetweenTwoPoints(Vector3 a, Vector3 b)
    {
        return Mathf.Atan2(a.y - b.y, a.x - b.x) * Mathf.Rad2Deg;
    }

    void Shoot()
    {
        GameObject newArrow = Instantiate(arrow, shotPoint.position, shotPoint.rotation);
        newArrow.GetComponent<Rigidbody2D>().velocity = -(transform.right * launchForce);
    }
        
    
}
