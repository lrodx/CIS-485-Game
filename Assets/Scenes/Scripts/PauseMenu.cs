
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public void ResumeGame()
    {
        Debug.Log("RESUME BUTTON CLICKED!");

        PondPauseController controller =
            FindFirstObjectByType<PondPauseController>();

        if (controller != null)
        {
            Debug.Log("Pond controller found. Resuming...");
            controller.StartCoroutine(controller.ResumeGame());
        }
        else
        {
            Debug.LogError("PondPauseController not found!");
        }
    }

    public void OpenSettings()
    {
        Debug.Log("Settings button clicked!");
    }

    public void QuitGame()
{
    Time.timeScale = 1f;
    SceneManager.LoadScene("TitleScreen3");
}
}

