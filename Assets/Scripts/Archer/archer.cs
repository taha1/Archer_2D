using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class archer : MonoBehaviour
{
    //public Variables
    public Animator animator;
    public GameObject RClavicle;
    public GameObject LClavicle;
    public GameObject Spine;
    public GameObject againButton;
    public GameObject nextLevelButton;
    [SerializeField] GameObject FinishMenu;
    public Image[] Lives;
    public Vector3 respawnPoint;
    public TextMeshProUGUI Result;
    public TextMeshProUGUI FinalScore;
    public int LevelNumber;

    //private Variables
    private LevelManager gameLevelManager;
    private Rigidbody2D rb;
    private int counter;
    private int numberOfLives = 5;

    // Start is called before the first frame update
    void Start()
    {
        gameLevelManager = FindObjectOfType<LevelManager>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        respawnPoint = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if(other.tag == "movingPlank")
        {
            transform.parent = null;

            if (Input.GetKey(KeyCode.Space))
            {
                rb.velocity = new Vector2(4, rb.velocity.y);
            }
        }

        if (other.tag == "movingPlank2")
        {
            transform.parent = null;

            if (Input.GetKey(KeyCode.Space))
            {
                rb.velocity = new Vector2(0, 10);
            }
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {

        if (other.tag == "movingPlank")
        {
            transform.parent = other.transform;
            rb.velocity = new Vector2(0, rb.velocity.y);

        }

        if (other.tag == "movingPlank2")
        {
            transform.parent = other.transform;
            rb.velocity = new Vector2(0, rb.velocity.y);

            if (Input.GetKey(KeyCode.Space))
            {
                transform.parent = null;
                rb.velocity = new Vector2(0, 10);
            }
        }
    }

        void OnTriggerEnter2D(Collider2D other)
    {

        if (other.tag == "FallDetector" || other.tag == "Spear")
        {
            //Respawn Player
            gameLevelManager.Respawn();

            //Decrement Life
            if (numberOfLives > 0)
                numberOfLives--;

            //erase Life Image
            Lives[numberOfLives].enabled = false;

            //Set counter to zero
            counter = 0;

            if (numberOfLives == 0)
            {
                //Restore RClavicle and LClavicle to animation
                RClavicle.transform.parent = Spine.transform;
                LClavicle.transform.parent = Spine.transform;

                //Set death animation
                archer_animations.setAnimator("Death");

                //Display finish menu
                FinishMenu.SetActive(true);
                Time.timeScale = 0f;
                FinalScore.text = "Archer is dead";
                Result.text = "Level " + LevelNumber + " failed";
                againButton.SetActive(true);
            }

        } else if (other.tag == "KillBox")
        {
            //Decrement Life
            if (numberOfLives > 0)
                numberOfLives--;

            //erase Life Image
            Lives[numberOfLives].enabled = false;

            //Set counter to zero
            counter = 0;

            if (numberOfLives == 0)
            {
                //Restore RClavicle and LClavicle to animation
                RClavicle.transform.parent = Spine.transform;
                LClavicle.transform.parent = Spine.transform;

                //Set death animation
                archer_animations.setAnimator("Death");

                //Display finish menu
                FinishMenu.SetActive(true);
                Time.timeScale = 0f;
                FinalScore.text = "Archer is dead";
                Result.text = "Level " + LevelNumber + " failed";
                againButton.SetActive(true);
            }
        }
        else if (other.tag == "CheckPoint")
        {
            respawnPoint = other.transform.position;

        } else if (other.tag == "power")
        {
            //Nothing
        } else if (other.tag == "Arrow")
        {
            //Nothing
        } else if (other.tag == "Climb")
        {
            //Nothing
        } else if (other.tag == "movingPlank" || other.tag == "movingPlank2")
        {
            //Nothing
        } else if (other.tag == "finishLine")
        {
            //Display Finish Menu
            FinishMenu.SetActive(true);

            //Display Result of Game
            if (gameLevelManager.power < 100)
            {
                Time.timeScale = 0f;
                FinalScore.text = "Final Score: " + gameLevelManager.power + "/100";
                Result.text = "Level " + LevelNumber + " failed";
                againButton.SetActive(true);
            }
            else
            {
                Time.timeScale = 0f;
                FinalScore.text = "Final Score: " + gameLevelManager.power + "/100";
                Result.text = "Level " + LevelNumber + " complete";
                nextLevelButton.SetActive(true);
            }
        }
        else
        {
            //Increment Attack counter
            counter++;

            if (counter >= 3)
            {
                //Decrement Life
                if (numberOfLives > 0)
                    numberOfLives--;

                //erase Life Image
                Lives[numberOfLives].enabled = false;

                //Set counter to zero
                counter = 0;

                if (numberOfLives == 0)
                {
                    //Restore RClavicle and LClavicle to animation
                    RClavicle.transform.parent = Spine.transform;
                    LClavicle.transform.parent = Spine.transform;

                    //Set death animation
                    archer_animations.setAnimator("Death");
                    GameManager.IsInputEnabled = false;

                    //Display finish menu
                    FinishMenu.SetActive(true);
                    Time.timeScale = 0f;
                    FinalScore.text = "Archer is dead";
                    Result.text = "Level " + LevelNumber + " failed";
                    againButton.SetActive(true);
                }
            }
        }

    }
}
