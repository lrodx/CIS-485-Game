
using UnityEngine;
using UnityEngine.InputSystem;

public class QuestChestInteraction : MonoBehaviour
{
    private bool playerNearby = false;
    private QuestManager questManager;

    void Start()
    {
        questManager = FindFirstObjectByType<QuestManager>();
    }

    void Update()
    {
        if (playerNearby &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (questManager != null)
            {
                questManager.ToggleJournal();
                Debug.Log("Quest Chest Opened!");
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            Debug.Log("Player is near Quest Chest");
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
        if (!playerNearby)
            return;

        float width = 360f;
        float height = 85f;

        float x = (Screen.width - width) / 2f;
        float y = Screen.height - height - 35f;

        // Dark shadow behind the wooden sign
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

        // Dark wooden background
        GUI.color = new Color(0.23f, 0.12f, 0.07f);
        GUI.DrawTexture(
            new Rect(x + 4, y + 4, width - 8, height - 8),
            Texture2D.whiteTexture
        );

        // Restore normal color
        GUI.color = Color.white;

        // Title
        GUIStyle titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.fontSize = 18;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.normal.textColor = new Color(1f, 0.85f, 0.55f);

        GUI.Label(
            new Rect(x + 10, y + 8, width - 20, 28),
            "FISHERMAN'S QUEST CHEST",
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
            "OPEN QUEST CHEST",
            messageStyle
        );
    }

}
