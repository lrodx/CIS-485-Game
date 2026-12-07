
using UnityEngine;
using UnityEngine.UI;

public class DisplaySettings : MonoBehaviour
{
    [Header("Display Controls")]
    [SerializeField] private Toggle fullscreenToggle;

    private void Start()
    {
        // Load saved fullscreen preference.
        bool fullscreen = PlayerPrefs.GetInt(
            "Fullscreen",
            Screen.fullScreen ? 1 : 0
        ) == 1;

        // Update checkbox without triggering its event.
        fullscreenToggle.SetIsOnWithoutNotify(fullscreen);

        // Apply fullscreen preference.
        Screen.fullScreen = fullscreen;

        // Listen for checkbox changes.
        fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
    }

    public void SetFullscreen(bool enabled)
    {
        Screen.fullScreen = enabled;

        // Save the player's choice.
        PlayerPrefs.SetInt("Fullscreen", enabled ? 1 : 0);
        PlayerPrefs.Save();

        Debug.Log("Fullscreen setting: " + enabled);
    }

    private void OnDestroy()
    {
        if (fullscreenToggle != null)
        {
            fullscreenToggle.onValueChanged.RemoveListener(SetFullscreen);
        }
    }
}
