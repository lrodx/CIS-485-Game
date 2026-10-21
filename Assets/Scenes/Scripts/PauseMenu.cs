using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public void ResumeGame()
    {
        Pause_Controller controller =
            FindFirstObjectByType<Pause_Controller>();

        if (controller != null)
        {
            controller.StartCoroutine(controller.ResumeGame());
        }
        else
        {
            Debug.LogError("Pause_Controller not found!");
        }
    }

    public void OpenSettings()
    {
        Debug.Log("Settings button clicked!");
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Title_Screen");
    }
}
