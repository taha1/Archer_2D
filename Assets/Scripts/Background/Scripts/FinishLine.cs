using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FinishLine : MonoBehaviour
{
    //Public Variables
    public Material Player_Female02_Lit;
    public Material Player_Female01_Lit;

    //Private Variables
    private float turnspeed = 50f;

    //Object Variable
    SpriteRenderer rend;
    GameObject archer;

    // Start is called before the first frame update
    void Start()
    {
        archer = GameObject.FindGameObjectWithTag("Cat");
        rend = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Time.deltaTime * turnspeed * new Vector3(0, 0, 30));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Cat")
        {
            //Change Lighting of Archer
            other.gameObject.transform.GetChild(1).GetComponent<SkinnedMeshRenderer>().materials[0] = Player_Female02_Lit;
           other.gameObject.transform.GetChild(1).GetComponent<SkinnedMeshRenderer>().materials[1] = Player_Female01_Lit;

            //Archer finishes the Level and fade out
            startFading();
        }
    }

    IEnumerator FadeOut()
    {
        for (float f = 1f; f >= -0.05f; f -= 0.05f)
        {
            Color c = archer.transform.GetChild(1).GetComponent<SkinnedMeshRenderer>().material.color;
            c.a = f;
            archer.transform.GetChild(1).GetComponent<SkinnedMeshRenderer>().material.color = c;
            yield return new WaitForSeconds(0.05f);
        }
    }

    public void startFading()
    {
        StartCoroutine("FadeOut");
    }
}
