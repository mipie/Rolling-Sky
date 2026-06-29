using TMPro;

using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public GameObject backgroundMusic;

    public void Setup(int scoreFinal)
    {
        gameObject.SetActive(true);

        if (scoreText != null)
        {
            scoreText.text = "Score: " + scoreFinal.ToString() + " Stars";
        }
        else
        {
            Debug.LogError("Attention ! La case 'Score Text' n'est pas reliée dans l'Inspecteur de ton GameOverScreen !");
        }
    
        if (backgroundMusic != null)
        {
            backgroundMusic.SetActive(false);
        }
    }

    public void RestartButton()
    {
        SceneManager.LoadScene("Game");
    }

    public void ExitButton()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
