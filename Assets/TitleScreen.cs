using UnityEngine;
using UnityEngine.SceneManagement;


public class TitleScreen : MonoBehaviour
{
    public string sceneToLoad;

    public void OnPlay() => SceneManager.LoadScene(sceneToLoad);
    public void OnOptions() => Debug.Log("Options clicked");
    public void OnQuit() => Application.Quit();
}