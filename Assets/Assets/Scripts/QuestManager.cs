
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }
    private bool showJournal = false;
    private int selectedTab = 0;

    private int fishCaught = 0;
    private int coins = 0;
    private int xp = 0;

    private Vector2 scrollPosition;

    private string[] questNames =
    {
        "First Catch",
        "Getting Started",
        "Fishing Rookie",
        "Pond Explorer",
        "Rising Angler",
        "Dedicated Fisher",
        "River Explorer",
        "Skilled Angler",
        "Fishing Expert",
        "Deep Water Hunter",
        "Master Angler",
        "Fishing Legend",
        "Ocean Champion",
        "Ultimate Fisher",
        "King of the Waters"
    };

    private int[] questTargets =
    {
        1, 3, 5, 8, 10,
        15, 20, 25, 30, 40,
        50, 65, 80, 100, 150
    };

    private int[] questRewards =
    {
        50, 75, 100, 125, 150,
        200, 250, 300, 350, 400,
        500, 650, 800, 1000, 1500
    };

    private bool[] completed = new bool[15];
    private bool[] claimed = new bool[15];

    private Texture2D pixel;
    private GUIStyle titleStyle;
    private GUIStyle textStyle;
    private GUIStyle smallStyle;
    private GUIStyle buttonStyle;

    private Color background = new Color(0.10f, 0.14f, 0.17f);
    private Color panel = new Color(0.17f, 0.22f, 0.24f);
    private Color gold = new Color(0.94f, 0.77f, 0.47f);
    private Color green = new Color(0.35f, 0.68f, 0.49f);

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        pixel = new Texture2D(1, 1);
        pixel.SetPixel(0, 0, Color.white);
        pixel.Apply();
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.qKey.wasPressedThisFrame)
            showJournal = !showJournal;

        // Temporary test key until fishing is implemented
        if (Keyboard.current.pKey.wasPressedThisFrame)
            CatchFish();
    }

    public void CatchFish()
    {
        fishCaught++;
        xp += 10;
        AchievementManager achievements =
    FindFirstObjectByType<AchievementManager>();

        if (achievements != null)
            achievements.RegisterFish(fishCaught);

        for (int i = 0; i < questNames.Length; i++)
        {
            if (!completed[i] && fishCaught >= questTargets[i])
            {
                completed[i] = true;
                Debug.Log("Quest completed: " + questNames[i]);
            }
        }
    }

    void DrawRect(Rect rect, Color color)
    {
        Color old = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, pixel);
        GUI.color = old;
    }

    void SetupStyles()
    {
        if (titleStyle != null)
            return;

        titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 24;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.normal.textColor = gold;

        textStyle = new GUIStyle(GUI.skin.label);
        textStyle.fontSize = 16;
        textStyle.normal.textColor = Color.white;

        smallStyle = new GUIStyle(GUI.skin.label);
        smallStyle.fontSize = 13;
        smallStyle.normal.textColor = new Color(0.75f, 0.82f, 0.82f);

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 14;
        buttonStyle.fontStyle = FontStyle.Bold;
    }

    void OnGUI()
    {
        SetupStyles();

        if (!showJournal)
            return;

        float width = Mathf.Min(650, Screen.width - 20);
        float height = Mathf.Min(540, Screen.height - 20);

        Rect window = new Rect(
            (Screen.width - width) / 2,
            (Screen.height - height) / 2,
            width,
            height
        );

        DrawRect(window, background);
        DrawRect(new Rect(window.x, window.y, width, 5), gold);

        GUILayout.BeginArea(new Rect(
            window.x + 20,
            window.y + 15,
            width - 40,
            height - 30
        ));

        GUILayout.Label("FISHING QUEST JOURNAL", titleStyle);
        GUILayout.Label("West Town Fishing Guild", smallStyle);

        GUILayout.Space(12);

        GUILayout.BeginHorizontal();
        GUILayout.Label("Fish: " + fishCaught, textStyle);
        GUILayout.Label("Coins: " + coins, textStyle);
        GUILayout.Label("Level: " + (xp / 100 + 1), textStyle);
        GUILayout.EndHorizontal();

        GUILayout.Space(15);

        GUILayout.BeginHorizontal();

        string[] tabs = { "Beginner", "Intermediate", "Advanced" };

        for (int i = 0; i < tabs.Length; i++)
        {
            if (GUILayout.Button(tabs[i], buttonStyle,
                GUILayout.Height(35)))
            {
                selectedTab = i;
                scrollPosition = Vector2.zero;
            }
        }

        GUILayout.EndHorizontal();
        GUILayout.Space(10);

        scrollPosition = GUILayout.BeginScrollView(scrollPosition);

        int start = selectedTab * 5;
        int end = start + 5;

        for (int i = start; i < end; i++)
        {
            GUILayout.BeginVertical(GUI.skin.box);

            GUILayout.Label(questNames[i], textStyle);

            int current = Mathf.Min(fishCaught, questTargets[i]);
            float progress = (float)current / questTargets[i];

            GUILayout.Label(
                completed[i] ? "COMPLETED!" :
                current + " / " + questTargets[i] + " fish",
                smallStyle
            );

            Rect bar = GUILayoutUtility.GetRect(100, 12);
            DrawRect(bar, new Color(0.25f, 0.30f, 0.32f));
            DrawRect(
                new Rect(bar.x, bar.y, bar.width * progress, bar.height),
                green
            );

            GUILayout.Space(5);

            GUILayout.BeginHorizontal();

            GUILayout.Label(
                "Reward: " + questRewards[i] + " coins",
                smallStyle
            );

            if (completed[i] && !claimed[i])
            {
                if (GUILayout.Button("CLAIM", GUILayout.Width(90)))
                {
                    claimed[i] = true;
                    coins += questRewards[i];
                    AchievementManager achievements =
    FindFirstObjectByType<AchievementManager>();

                    if (achievements != null)
                        achievements.RegisterCoinsEarned(questRewards[i]);
                }
            }
            else if (claimed[i])
            {
                GUILayout.Label("CLAIMED", smallStyle);
            }

            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
            GUILayout.Space(8);
        }

        GUILayout.EndScrollView();

        GUILayout.Space(8);
        GUILayout.Label("Q = Close Journal   |   P = Test Fishing", smallStyle);

        GUILayout.EndArea();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;

        if (pixel != null)
            Destroy(pixel);
    }

    public void ToggleJournal()
    {
        showJournal = !showJournal;
    }

    public int GetCoins()
    {
        return coins;
    }

    public void AddCoins(int amount)
    {
        if (amount > 0)
            coins += amount;
    }

    public bool SpendCoins(int amount)
    {
        if (amount < 0 || coins < amount)
            return false;

        coins -= amount;
        return true;
    }


}
