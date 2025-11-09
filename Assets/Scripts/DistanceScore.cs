using UnityEngine;
using UnityEngine.UI;

public class DistanceScore : MonoBehaviour
{
    public Text scoreText;
    public Text highscoreText;

    private float currentDistance = 0f;
    private int highscore = 0;
    private Vector3 startPosition;
    private const string HighScoreKey = "HighScore";

    void Start()
    {
        startPosition = transform.position;
        // Load the high score immediately when the game starts
        highscore = PlayerPrefs.GetInt(HighScoreKey, 0);
        UpdateHighScoreText();
    }

    void Update()
    {
        // 1. Calculate and update current distance
        currentDistance = transform.position.x - startPosition.x;
        if (currentDistance < 0) currentDistance = 0;

        int currentScoreInt = Mathf.FloorToInt(currentDistance);
        scoreText.text = "Distance: " + currentScoreInt.ToString() + "m";

        // 2. Dynamically check and save high score if a new record is hit
        if (currentScoreInt > highscore)
        {
            highscore = currentScoreInt;
            PlayerPrefs.SetInt(HighScoreKey, highscore);
            UpdateHighScoreText();
        }
    }

    // Helper function to update the UI text
    private void UpdateHighScoreText()
    {
        highscoreText.text = "High Score: " + highscore.ToString() + "m";
    }
}