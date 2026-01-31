using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class power : MonoBehaviour
{
    private LevelManager gameLevelManager;
    // Start is called before the first frame update
    void Start()
    {
        gameLevelManager = FindObjectOfType<LevelManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {

        //Attack if player touch me
        if (other.tag == "Cat")
        {
            gameLevelManager.addScore();
            Destroy(GameObject.FindGameObjectWithTag("power"));
            // transform.parent.gameObject.SetActive(false);
            //Destroy(GameObject.Find("power"));
        }
    }
}
