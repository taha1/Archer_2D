using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class fireball : MonoBehaviour
{
    //private Variables
    private float timer = 0.0f;
    
    //Object Variables
    SpriteRenderer rend;


    // Start is called before the first frame update
    void Start()
    {
        rend = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > 2)
        {
            this.gameObject.SetActive(false);
            timer = 0;
        }
    }

    IEnumerator FadeOut()
    {
        for(float f = 1f; f >= -0.05f; f -= 0.05f)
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

    private void OnTriggerEnter2D(Collider2D other)
    {

        //Attack if player touch me
        if (other.tag == "Cat")
        {
            archer_animations.setAnimator("Damage_Weak");
            Destroy(this);
        }
    }
}
