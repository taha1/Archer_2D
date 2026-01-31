using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFlowCat : MonoBehaviour
{
    // Start is called before the first frame update
    public Transform Cat;
    private Vector3 offset;
    void Start()
    {
        //Cat = GameObject.FindGameObjectWithTag("Cat").transform;
        offset = Cat.position - this.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.position = Cat.position - offset;
    }
}
