using UnityEngine;
using UnityEngine.SceneManagement;

public class OpenTitle : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OpenTitleScreen()
    {
        SceneManager.LoadScene("TitleScreen");
        Time.timeScale = 1f; 
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
