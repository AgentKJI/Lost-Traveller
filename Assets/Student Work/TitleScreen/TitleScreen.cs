using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreen : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Spawned");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenLevel()
    {
        FindObjectOfType<getSeed>().SaveSeed();
        SceneManager.LoadScene("Game");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

}
