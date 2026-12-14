using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void play()
    {
        SceneManager.LoadScene("Level 1");
    }

    public void quit()
    {
        Application.Quit();
    }

    public void howToPlay()
    {

    }

}
