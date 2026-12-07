
using UnityEngine;
using UnityEngine.Audio;

public class GameSettingsInitializer : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;

    private void Awake()
    {
        // Load saved audio preferences.
        ApplyVolume(
            "MasterVolume",
            PlayerPrefs.GetFloat("MasterVolume", 1f)
        );

        ApplyVolume(
            "MusicVolume",
            PlayerPrefs.GetFloat("MusicVolume", 1f)
        );

        ApplyVolume(
            "SFXVolume",
            PlayerPrefs.GetFloat("SFXVolume", 1f)
        );

        // Load saved fullscreen preference.
        if (PlayerPrefs.HasKey("Fullscreen"))
        {
            Screen.fullScreen =
                PlayerPrefs.GetInt("Fullscreen") == 1;
        }
    }

    private void ApplyVolume(string parameter, float value)
    {
        float decibels =
            Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;

        audioMixer.SetFloat(parameter, decibels);
    }
}
