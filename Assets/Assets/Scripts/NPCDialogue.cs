
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class NPCDialogue : MonoBehaviour
{
    private Transform player;
    private FishingSupplyShop supplyShop;

    public float interactionDistance = 3.5f;

    private bool talking = false;
    private bool nearby = false;
    private int dialoguePage = 0;
    private string currentText = "";
    private float visibleCharacters = 0f;
    private float typingSpeed = 35f;

    private List<string> history = new List<string>();

    private GUIStyle titleStyle;
    private GUIStyle textStyle;
    private GUIStyle buttonStyle;
    private GUIStyle smallStyle;

    private Color gold = new Color(0.94f, 0.77f, 0.47f);
    private Color dark = new Color(0.10f, 0.14f, 0.17f);

    void Start()
    {
        GameObject playerObject =
            GameObject.FindWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;

        supplyShop =
            FindFirstObjectByType<FishingSupplyShop>();
    }

    void Update()
    {
        if (player == null)
            return;

        nearby = Vector2.Distance(
            transform.position,
            player.position) < interactionDistance;

        if (!nearby)
        {
            if (talking)
                CloseDialogue();

            if (supplyShop != null && supplyShop.IsOpen)
                supplyShop.CloseShop();

            return;
        }

        // Prevent dialogue from opening over the shop
        if (supplyShop != null && supplyShop.IsOpen)
            return;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (!talking)
                OpenDialogue();
        }

        if (talking)
        {
            visibleCharacters += Time.deltaTime * typingSpeed;

            if (Keyboard.current.escapeKey.wasPressedThisFrame)
                CloseDialogue();
        }
    }

    void OpenDialogue()
    {
        talking = true;
        Pause_Controller.menuOpen = true;
        dialoguePage = 0;
        history.Clear();

        SetDialogue(
            "Welcome, young angler! " +
            "What can I do for you today?");
    }

    void CloseDialogue()
    {
        talking = false;
        dialoguePage = 0;
        Pause_Controller.menuOpen = false;
    }

    void OpenSupplyShop()
    {
        if (supplyShop == null)
            supplyShop =
                FindFirstObjectByType<FishingSupplyShop>();

        if (supplyShop != null)
        {
            CloseDialogue();
            supplyShop.OpenShop();
        }
        else
        {
            SetDialogue(
                "Sorry, the supply shop is unavailable.");
        }
    }

    void SetDialogue(string message)
    {
        currentText = message;
        visibleCharacters = 0f;
        history.Add(message);
    }

    void ChooseOption(int choice)
    {
        if (dialoguePage == 0)
        {
            dialoguePage = choice;

            switch (choice)
            {
                case 1:
                    SetDialogue(
                        "The pond is perfect for beginners. " +
                        "The beach has stronger currents, " +
                        "but you might find unusual fish there.");
                    break;

                case 2:
                    SetDialogue(
                        "Patience is everything! Watch the water " +
                        "closely and don't rush your cast. " +
                        "A good angler knows when to wait.");
                    break;

                case 3:
                    SetDialogue(
                        "I've spent thirty years fishing these waters. " +
                        "Once, I nearly caught a golden fish " +
                        "as big as this entire shop!");
                    break;
            }
        }
        else
        {
            dialoguePage = 0;

            SetDialogue(
                "Anything else you'd like to know, angler?");
        }
    }

    void SetupStyles()
    {
        if (titleStyle != null)
            return;

        titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 21;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.normal.textColor = gold;

        textStyle = new GUIStyle(GUI.skin.label);
        textStyle.fontSize = 16;
        textStyle.wordWrap = true;
        textStyle.normal.textColor = Color.white;

        smallStyle = new GUIStyle(GUI.skin.label);
        smallStyle.fontSize = 15;
        smallStyle.fontStyle = FontStyle.Bold;
        smallStyle.alignment = TextAnchor.MiddleCenter;
        smallStyle.normal.textColor = gold;

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 15;
        buttonStyle.alignment = TextAnchor.MiddleLeft;
        buttonStyle.wordWrap = true;
    }

    void OnGUI()
    {
        if (supplyShop != null && supplyShop.IsOpen)
            return;

        SetupStyles();

        if (nearby && !talking)
        {
            GUI.Box(
                new Rect(
                    Screen.width / 2 - 160,
                    Screen.height - 100,
                    320,
                    45),
                "");

            GUI.Label(
                new Rect(
                    Screen.width / 2 - 150,
                    Screen.height - 100,
                    300,
                    45),
                "E - TALK TO SHOPKEEPER",
                smallStyle);
        }

        if (!talking)
            return;

        float width = Mathf.Min(680, Screen.width - 20);
        float height = Mathf.Min(340, Screen.height - 20);
        float x = (Screen.width - width) / 2;
        float y = Screen.height - height - 10;

        Color old = GUI.color;

        GUI.color = dark;
        GUI.DrawTexture(
            new Rect(x, y, width, height),
            Texture2D.whiteTexture);

        GUI.color = gold;
        GUI.DrawTexture(
            new Rect(x, y, width, 5),
            Texture2D.whiteTexture);

        GUI.color = old;

        GUILayout.BeginArea(
            new Rect(x + 20, y + 15,
                width - 40, height - 25));

        GUILayout.Label(
            "OLD FINN - FISHING SHOPKEEPER", titleStyle);

        GUILayout.Space(10);

        int count = Mathf.Clamp(
            Mathf.FloorToInt(visibleCharacters),
            0, currentText.Length);

        GUILayout.Label(
            currentText.Substring(0, count),
            textStyle);

        GUILayout.Space(15);

        if (count < currentText.Length)
        {
            if (GUILayout.Button("Show full dialogue"))
                visibleCharacters = currentText.Length;
        }
        else if (dialoguePage == 0)
        {
            if (GUILayout.Button(
                "1. I'd like to buy fishing supplies.",
                buttonStyle, GUILayout.Height(30)))
            {
                OpenSupplyShop();
            }

            if (GUILayout.Button(
                "2. Where should I fish?",
                buttonStyle, GUILayout.Height(30)))
            {
                ChooseOption(1);
            }

            if (GUILayout.Button(
                "3. Give me some fishing tips.",
                buttonStyle, GUILayout.Height(30)))
            {
                ChooseOption(2);
            }

            if (GUILayout.Button(
                "4. Tell me your story.",
                buttonStyle, GUILayout.Height(30)))
            {
                ChooseOption(3);
            }
        }
        else
        {
            if (GUILayout.Button(
                "Ask something else", buttonStyle))
            {
                ChooseOption(0);
            }
        }

        if (GUILayout.Button(
            "Goodbye", buttonStyle, GUILayout.Height(30)))
        {
            CloseDialogue();
        }

        GUILayout.EndArea();
    }
}
