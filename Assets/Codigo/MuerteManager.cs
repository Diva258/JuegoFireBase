using UnityEngine;
using TMPro;

public class MuerteManager : MonoBehaviour
{
    public TMP_Text scoreText;
    public FirestoreHighScore firestoreHighScore;

    void Start()
    {
        // Show the player’s score from the last game (if you’re storing it)
        if (scoreText != null)
        {
            scoreText.text = "Your Score: " + PlayerData.lastScore;
        }

        // Load and show highscores
        firestoreHighScore.DisplayHighScores();
    }

    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainGame");
    }

    public void GoToMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Menu");
    }
}
