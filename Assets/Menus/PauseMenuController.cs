using UnityEngine;

public class PauseMenuController : MonoBehaviour
{
    // Drag your MenuPanel GameObject into this slot in the Unity Inspector
    public GameObject menuPanel; 

    void Update()
    {
        // Detects if the Escape key is pressed (Change KeyCode.Escape to any key you want)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleMenu();
        }
    }

    public void ToggleMenu()
    {
        // Alternates the menu between active (visible) and inactive (hidden)
        bool isActive = menuPanel.activeSelf;
        menuPanel.SetActive(!isActive);

        // Optional: Pause time when the menu is open, resume when closed
        Time.timeScale = isActive ? 1f : 0f; 
    }
}
