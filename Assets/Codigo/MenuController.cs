using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public TMP_InputField usernameInput; // Assign in Inspector
    public string gameSceneName = "MainGame";

    public void StartGame()
    {
        if (string.IsNullOrEmpty(usernameInput.text))
        {
            Debug.LogWarning("Please enter a username!");
            return;
        }

        // Save username for next scene
        PlayerData.username = usernameInput.text;

        // Load game scene
        SceneManager.LoadScene(gameSceneName);
    }
}
