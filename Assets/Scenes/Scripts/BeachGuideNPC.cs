
using UnityEngine;
using UnityEngine.InputSystem;

public class BeachGuideNPC : MonoBehaviour
{
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private GameObject dialoguePanel;

    private bool playerNearby = false;
    private bool dialogueOpen = false;

    private void Start()
    {
        interactionPrompt.SetActive(false);
        dialoguePanel.SetActive(false);
    }

    private void Update()
    {
        if (!playerNearby || Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            dialogueOpen = !dialogueOpen;

            dialoguePanel.SetActive(dialogueOpen);
            interactionPrompt.SetActive(!dialogueOpen);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            interactionPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            dialogueOpen = false;

            interactionPrompt.SetActive(false);
            dialoguePanel.SetActive(false);
        }
    }
}
