using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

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
