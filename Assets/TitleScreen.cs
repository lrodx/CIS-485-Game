using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreen : MonoBehaviour
{
    public void OnPlay()
    {
        if (Player_Stats.scene != null)
        {
            Scene_Fader.Instance.LoadScene(Player_Stats.scene);
        }
        else
        {
            Scene_Fader.Instance.LoadScene("Inn_Floor_2");
        }
    }

    public void OpenSettings()
    {
        if (!SceneManager.GetSceneByName("Settings_Scene").isLoaded)
        {
            SceneManager.LoadSceneAsync(
                "Settings_Scene",
                LoadSceneMode.Additive
            );
        }
    }

    public void OnQuit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}