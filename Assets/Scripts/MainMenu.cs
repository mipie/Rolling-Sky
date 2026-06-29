using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject controlPanel;
    public GameObject mainMenu;
    public void PlayGame()
    {
        SceneManager.LoadScene("Game");
    }
    
    public void OpenControlPanel()
    {
        controlPanel.SetActive(true);
        mainMenu.SetActive(false);
    }
    
    public void CloseControlPanel()
    {
        controlPanel.SetActive(false);
        mainMenu.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
