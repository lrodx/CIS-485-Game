using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    private GameObject player;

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
        Player_Stats.scene = SceneManager.GetActiveScene().name;
        player = GameObject.Find("Player");
        Player_Stats.location = new Vector2 (player.GetComponent<Transform>().position.x, player.GetComponent<Transform>().position.y);
        Scene_Change_Data.new_position = new Vector2(player.GetComponent<Transform>().position.x, player.GetComponent<Transform>().position.y);
        Scene_Change_Data.has_position = true;
        SceneManager.LoadScene("Title_Screen");
    }
}
