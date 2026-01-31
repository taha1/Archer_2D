using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class quit : MonoBehaviour
{
    // Start is called before the first frame update
    public void QuitGame(){
        Application.Quit();
    }

    public void PlayGame2(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex+2);
    }

    public void PlayGame3(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex+3);
    }

}
