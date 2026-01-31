using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{

    //Public Variables
    public float respawnDelay;
    public archer gamePlayer;
    public int power;
    public Text scoreText;

    // Start is called before the first frame update
    void Start()
    {
        gamePlayer = FindObjectOfType<archer>();
        if(scoreText != null){
            scoreText.text = "Score:" + power;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Respawn()
    {
        StartCoroutine("RespawnCoroutine");
    }

    public IEnumerator RespawnCoroutine()
    {
        gamePlayer.gameObject.SetActive(false);
        yield return new WaitForSeconds(respawnDelay);
        gamePlayer.transform.position = gamePlayer.respawnPoint;
        gamePlayer.gameObject.SetActive(true);
    }

    public void addScore()
    {
        power += 10;
        scoreText.text = "Score:" + power + "/100";
    }
}
