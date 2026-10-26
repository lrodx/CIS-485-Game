using UnityEngine;
using UnityEngine.InputSystem;

public class FishingControls : MonoBehaviour
{
    public GameObject rod;
    public GameObject bobber;
    public AudioSource audioSource;
    public AudioClip castSound;

    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            bool fishing = !rod.activeSelf;
            if (fishing) audioSource.PlayOneShot(castSound);
            rod.SetActive(fishing);
            bobber.SetActive(fishing);
        }
    }
}
