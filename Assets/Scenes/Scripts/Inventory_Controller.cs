using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Inventory_Controller : MonoBehaviour
{
    private bool isPaused = false;
    private bool isLoading = false;

    void Update()
    {
        if (isLoading)
            return;

        if (Keyboard.current != null && Keyboard.current.iKey.wasPressedThisFrame)
        {
            if (isPaused)
                StartCoroutine(ResumeGame());
            else
                StartCoroutine(PauseGame());
        }
        if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
        {
            Player_Inventory.Items.Clear();
        }
    }

    IEnumerator PauseGame()
    {
        isLoading = true;

        // Load Pause_Scene without removing pond
        AsyncOperation operation = SceneManager.LoadSceneAsync("Inventory", LoadSceneMode.Additive);

        isPaused = true;
        isLoading = false;

        yield return operation;
    }

    public IEnumerator ResumeGame()
    {
        isLoading = true;

        // Close Inventory
        AsyncOperation operation = SceneManager.UnloadSceneAsync("Inventory");

        isPaused = false;
        isLoading = false;
        
        yield return operation;
    }
}
