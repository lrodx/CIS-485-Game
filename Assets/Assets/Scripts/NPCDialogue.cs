
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class NPCDialogue : MonoBehaviour
{
    private Transform player;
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
        GameObject playerObject = GameObject.FindWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
        else
            Debug.LogWarning("NPCDialogue: Player tag not found.");
    }

    void Update()
    {
        if (player == null || Keyboard.current == null)
            return;

        nearby = Vector2.Distance(
            transform.position, player.position) < 2.5f;

        if (!nearby && talking)
            CloseDialogue();

        if (nearby && Keyboard.current.eKey.wasPressedThisFrame)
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
        dialoguePage = 0;
        history.Clear();

        SetDialogue(
            "Welcome, young angler! The waters have been " +
            "restless lately. What brings you here?");
    }

    void CloseDialogue()
    {
        talking = false;
        dialoguePage = 0;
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
        smallStyle.fontSize = 13;
        smallStyle.normal.textColor = gold;

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 15;
        buttonStyle.alignment = TextAnchor.MiddleLeft;
        buttonStyle.wordWrap = true;
    }

    void OnGUI()
    {
        SetupStyles();

        if (nearby && !talking)
        {
            GUI.Label(
                new Rect(Screen.width / 2 - 110,
                    Screen.height - 95, 250, 35),
                "Press E to talk to Shopkeeper",
                smallStyle);
        }

        if (!talking)
            return;

        float width = Mathf.Min(680, Screen.width - 20);
        float height = 285;
        float x = (Screen.width - width) / 2;
        float y = Screen.height - height - 20;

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
            new Rect(x + 20, y + 15, width - 40, height - 25));

        GUILayout.Label("OLD FINN - FISHING SHOPKEEPER", titleStyle);
        GUILayout.Space(10);

        int count = Mathf.Clamp(
            Mathf.FloorToInt(visibleCharacters),
            0, currentText.Length);

        GUILayout.Label(currentText.Substring(0, count), textStyle);

        GUILayout.Space(15);

        if (count < currentText.Length)
        {
            if (GUILayout.Button("Show full dialogue"))
                visibleCharacters = currentText.Length;
        }
        else if (dialoguePage == 0)
        {
            if (GUILayout.Button("1. Where should I fish?", buttonStyle))
                ChooseOption(1);

            if (GUILayout.Button("2. Give me some fishing tips.", buttonStyle))
                ChooseOption(2);

            if (GUILayout.Button("3. Tell me your story.", buttonStyle))
                ChooseOption(3);
        }
        else
        {
            if (GUILayout.Button("Ask something else", buttonStyle))
                ChooseOption(0);
        }

        if (GUILayout.Button("Goodbye", buttonStyle))
            CloseDialogue();

        GUILayout.EndArea();
    }
}
