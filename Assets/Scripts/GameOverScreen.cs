// using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{
    // public TextMeshPro
    public void Setup()
    {
        gameObject.SetActive(true);
    }

    public void RestartButton()
    {
        SceneManager.LoadScene("SampleScene"); // a changer le nom de la scene
    }

    public void ExitButton()
    {
        SceneManager.LoadScene("MainMenu"); // A completer la scene main menu
    }
}
