using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float smoothing;
    Vector3 offset;

    void LateUpdate()
    {
        if (player.transform.eulerAngles.y < 210)
        {
            offset = new Vector3(10f, 3.5f, -3f);
           // transform.position = player.position + offset;
            transform.position = Vector3.Lerp(transform.position, player.position + offset, smoothing * Time.deltaTime);
        }
        else
        {
            offset = new Vector3(-5f, 3.5f, -3f);
          //  transform.position = player.position + offset;
            transform.position = Vector3.Lerp(transform.position, player.position + offset, smoothing * Time.deltaTime);
        }
    }
}
