using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreen : MonoBehaviour
{
    public void OnPlay() {
        if (Player_Stats.scene != null)
        {
            SceneManager.LoadScene(Player_Stats.scene);
        }
        else
        {
            SceneManager.LoadScene("Pond");
        }
    }

    //public void OnSettings()
    //{

    //}

    public void OnQuit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}