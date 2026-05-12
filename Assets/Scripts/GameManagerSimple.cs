using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System;

//Global manger for score and UI
//Create an empty GameObject "GameManager" and attach this script to it
//Assign ScoreText and MessageText in the inspector

public class GameManagerSimple : MonoBehaviour
{
    //Create a Singleton Loop: Create an interface of this object and point it at itself
    public static GameManagerSimple Instance;

    //Define UI Elements
    [Header("UI")]
    public TextMeshProUGUI ScoreText;
    public TextMeshProUGUI MessageText;
    public TextMeshProUGUI HealthText; // NEW display as "Health: X/Y" where X is current health and Y is max health
    public TextMeshProUGUI TimerText; // NEW display as "Time: Xs" where X is the remaining time in seconds

    //Define Global Variable
    private int score = 0;
    private bool gameOver = false;

    //Simple Singleton loop using void Awake()
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Start is called before the first frame update
    void Start()
    {
        UpdateScoreUI();
        ShowMessage(""); //Empty at the start
        StartTimer(20f); //Initialize timer display to 30s
    }

    // Update is called once per frame
    void Update()
    {
        //handle win lose and restart
        if (gameOver && Input.GetKeyDown(KeyCode.Space))
        {
            Time.timeScale = 1f; //Unfreeze the game
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); //Reload the current scene
        }
    }

    //Void to add score
    public void AddScore(int amount)
    {
        if (gameOver) return; //Don't add score if the game is over
        score += amount;
        //Call method to update the UI
        UpdateScoreUI();
    }

    //Void to set health display
    public void SetHealth(int currentHealth, int maxHealth)
    {
        if (HealthText != null) HealthText.text = "Health: " + currentHealth + "/" + maxHealth;
    }

    //Void to show messages
    public void ShowMessage(string msg)
    {
        if (MessageText != null) MessageText.text = msg;
    }

    //Timer
    public void StartTimer(float duration)
    {
        StartCoroutine(TimerCoroutine(duration));
    }

    private IEnumerator TimerCoroutine(float duration)
    {
        float remaining = duration;

        while (remaining > 0f)
        {
            if (!gameOver) // Stop counting if game ends early
            {
                remaining -= Time.deltaTime;
                if (TimerText != null)
                    TimerText.text = "Time: " + Mathf.CeilToInt(remaining) + "s";
            }
            yield return null;
        }

        // Clamp display to 0 when done
        if (TimerText != null)
            TimerText.text = "Time: 0s";

        if (!gameOver)
            Lose(); // Time's up = lose
    }

    //Void to win
    public void Win()
    { 
        gameOver = true;
        ShowMessage("YOU WIN! - Press Space to Restart");
        //Set timescale to 0 to freeze the game
        Time.timeScale = 0f; //Freeze the game
    }

    //Void to lose
    public void Lose()
    {
        gameOver = true;
        ShowMessage("GAME OVER! - Press Space to Restart");
        //Set timescale to 0 to freeze the game
        Time.timeScale = 0f; //Freeze the game
    }

    //Void to Load Next Level
    public void LoadNextScene()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1; //Get the index of the next scene
        SceneManager.LoadScene(nextSceneIndex); //Load the next scene
    }

    //Void to update the UI
    private void UpdateScoreUI()
    {
        if (ScoreText != null) ScoreText.text = "Score: " + score;
    }

}
