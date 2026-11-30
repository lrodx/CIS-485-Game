
using UnityEngine;
using UnityEngine.InputSystem;

public class QuestChestInteraction : MonoBehaviour
{
    private bool playerNearby = false;
    private bool isQuestBoardOpen = false;

    void Update()
    {
        if (playerNearby &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (QuestManager.Instance != null)
            {
                Pause_Controller.menuOpen = !Pause_Controller.menuOpen;
                QuestManager.Instance.ToggleJournal();
                Debug.Log("Quest Board Opened!");
                isQuestBoardOpen = !isQuestBoardOpen;
            }
        }
        else if (Keyboard.current.escapeKey.wasPressedThisFrame && isQuestBoardOpen)
        {
            if (QuestManager.Instance != null)
            {
                Pause_Controller.menuOpen = false;
                QuestManager.Instance.ToggleJournal();
                Debug.Log("Quest Board Closed!");
                isQuestBoardOpen = false;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            Debug.Log("Player is near Quest Board");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }

    void OnGUI()
    {
        if (!playerNearby || isQuestBoardOpen)
            return;

        float width = 360f;
        float height = 85f;

        float x = (Screen.width - width) / 2f;
        float y = Screen.height - height - 35f;

        Color oldColor = GUI.color;

        // Dark shadow
        GUI.color = new Color(0.05f, 0.03f, 0.02f, 0.8f);
        GUI.DrawTexture(
            new Rect(x + 5, y + 5, width, height),
            Texture2D.whiteTexture
        );

        // Golden outer border
        GUI.color = new Color(0.90f, 0.68f, 0.32f);
        GUI.DrawTexture(
            new Rect(x, y, width, height),
            Texture2D.whiteTexture
        );

        // Wooden background
        GUI.color = new Color(0.23f, 0.12f, 0.07f);
        GUI.DrawTexture(
            new Rect(x + 4, y + 4, width - 8, height - 8),
            Texture2D.whiteTexture
        );

        GUI.color = Color.white;

        // Title
        GUIStyle titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.fontSize = 18;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.normal.textColor = new Color(1f, 0.85f, 0.55f);

        GUI.Label(
            new Rect(x + 10, y + 8, width - 20, 28),
            "FISHERMAN'S QUEST BOARD",
            titleStyle
        );

        // E key button
        GUIStyle keyStyle = new GUIStyle(GUI.skin.box);
        keyStyle.fontSize = 22;
        keyStyle.fontStyle = FontStyle.Bold;
        keyStyle.alignment = TextAnchor.MiddleCenter;
        keyStyle.normal.textColor = Color.white;

        GUI.Box(
            new Rect(x + 55, y + 43, 42, 32),
            "E",
            keyStyle
        );

        // Interaction message
        GUIStyle messageStyle = new GUIStyle(GUI.skin.label);
        messageStyle.fontSize = 16;
        messageStyle.fontStyle = FontStyle.Bold;
        messageStyle.normal.textColor = Color.white;

        GUI.Label(
            new Rect(x + 110, y + 44, 230, 30),
            "VIEW QUESTS",
            messageStyle
        );

        GUI.color = oldColor;
    }
}
