using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Pause_Controller : MonoBehaviour
{
    private bool isPaused = false;
    private bool isLoading = false;
    public static bool menuOpen = false;

    void Update()
    {
        if (isLoading)
            return;
        if (SceneManager.GetSceneByName("Settings_Scene").isLoaded)

            return;    

        if (Keyboard.current != null &&
    Keyboard.current.escapeKey.wasPressedThisFrame)

        {
            if (menuOpen) {
                StartCoroutine(Block_Input(0.2f));
                return;
            }
            else 
            {
                if (isPaused)
                    StartCoroutine(ResumeGame());
                else
                    StartCoroutine(PauseGame());
            }
        }
    }

    IEnumerator Block_Input(float duration)
    {
        isLoading = true;
        yield return new WaitForSecondsRealtime(duration);
        isLoading = false;
    }

    IEnumerator PauseGame()
    {
        isLoading = true;

        // Load Pause_Scene without removing pond
        AsyncOperation operation = SceneManager.LoadSceneAsync(
            "Pause_Scene",
            LoadSceneMode.Additive
        );

        if (operation == null)
        {
            isLoading = false;
            yield break;
        }

        yield return operation;

        // Freeze gameplay
        Time.timeScale = 0f;
        isPaused = true;
        isLoading = false;
    }

    public IEnumerator ResumeGame()
    {
        isLoading = true;

        // Return game speed to normal
        Time.timeScale = 1f;

        // Close Pause_Scene
        AsyncOperation operation =
            SceneManager.UnloadSceneAsync("Pause_Scene");

        if (operation != null)
            yield return operation;

        isPaused = false;
        isLoading = false;
    }
}
