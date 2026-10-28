using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    private GameObject player;

    public void ResumeGame()
    {
        Debug.Log("RESUME BUTTON CLICKED!");

        Pause_Controller controller =
            FindFirstObjectByType<Pause_Controller>();

        if (controller != null)
        {
            Debug.Log("Pond controller found. Resuming...");
            controller.StartCoroutine(controller.ResumeGame());
        }
        else
        {
            Debug.LogError("Pause_Controller not found!");
        }
    }

    
    public void OpenSettings()
    {
        StartCoroutine(OpenSettingsCoroutine());
    }

    private IEnumerator OpenSettingsCoroutine()
    {
        // Prevent opening Settings twice.
        if (SceneManager.GetSceneByName("Settings_Scene").isLoaded)
            yield break;

        // Load settings while keeping Pond and Pause loaded.
        AsyncOperation operation = SceneManager.LoadSceneAsync(
            "Settings_Scene",
            LoadSceneMode.Additive
        );

        if (operation != null)
            yield return operation;
    }


    public void QuitGame()
    {
        Time.timeScale = 1f;
        Player_Stats.scene = SceneManager.GetActiveScene().name;
        player = GameObject.Find("Player");
        Player_Stats.location = new Vector2 (player.GetComponent<Transform>().position.x, player.GetComponent<Transform>().position.y);
        Scene_Change_Data.new_position = new Vector2(player.GetComponent<Transform>().position.x, player.GetComponent<Transform>().position.y);
        Scene_Change_Data.has_position = true;
        SceneManager.LoadScene("Title_Screen");
    }
}


