
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingsMenuController : MonoBehaviour
{
    [Header("Settings Panels")]
    public GameObject mainMenuContent;
    public GameObject audioPanel;
    public GameObject displayPanel;
    public GameObject controlsPanel;

    private bool isTransitioning = false;
    private GameObject pauseCanvas;

    private void Start()
    {
        mainMenuContent.SetActive(true);
        audioPanel.SetActive(false);
        displayPanel.SetActive(false);
        controlsPanel.SetActive(false);

        Scene pauseScene =
            SceneManager.GetSceneByName("Pause_Scene");

        if (!pauseScene.isLoaded)
            return;

        foreach (GameObject root in pauseScene.GetRootGameObjects())
        {
            Canvas canvas = root.GetComponentInChildren<Canvas>();

            if (canvas != null)
            {
                pauseCanvas = canvas.gameObject;
                pauseCanvas.SetActive(false);
                break;
            }
        }
    }

    public void OpenAudio()
    {
        ShowPanel(audioPanel);
    }

    public void OpenDisplay()
    {
        ShowPanel(displayPanel);
    }

    public void OpenControls()
    {
        ShowPanel(controlsPanel);
    }

    private void ShowPanel(GameObject selectedPanel)
    {
        mainMenuContent.SetActive(false);
        audioPanel.SetActive(selectedPanel == audioPanel);
        displayPanel.SetActive(selectedPanel == displayPanel);
        controlsPanel.SetActive(selectedPanel == controlsPanel);
    }

    public void BackToMainSettings()
    {
        audioPanel.SetActive(false);
        displayPanel.SetActive(false);
        controlsPanel.SetActive(false);
        mainMenuContent.SetActive(true);
    }

    public void BackToPause()
    {
        if (!isTransitioning)
            StartCoroutine(CloseSettings());
    }

    private IEnumerator CloseSettings()
    {
        isTransitioning = true;

        if (pauseCanvas != null)
            pauseCanvas.SetActive(true);

        AsyncOperation operation =
            SceneManager.UnloadSceneAsync("Settings_Scene");

        if (operation != null)
            yield return operation;

        if (SceneManager.GetSceneByName("Pause_Scene").isLoaded)
            Time.timeScale = 0f;
    }
}

