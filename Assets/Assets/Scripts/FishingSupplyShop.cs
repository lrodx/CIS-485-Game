
using UnityEngine;
using UnityEngine.InputSystem;

public class FishingSupplyShop : MonoBehaviour
{
    private bool playerNearby = false;
    private bool shopOpen = false;

    private QuestManager questManager;
    private Vector2 scrollPosition;

    private string[] itemNames =
    {
        "Basic Bait",
        "Fishing Hook",
        "Fishing Line",
        "Improved Fishing Rod",
        "Tackle Box"
    };

    private string[] descriptions =
    {
        "Starter bait for catching fish",
        "A basic hook for fishing",
        "A stronger fishing line",
        "An upgraded fishing rod",
        "A box for storing fishing equipment"
    };

    private int[] prices = { 50, 75, 100, 200, 300 };
    private bool[] purchased = new bool[5];

    private GUIStyle titleStyle;
    private GUIStyle itemStyle;
    private GUIStyle smallStyle;

    private Color background = new Color(0.10f, 0.14f, 0.17f);
    private Color gold = new Color(0.94f, 0.77f, 0.47f);

    void Start()
    {
        questManager = FindFirstObjectByType<QuestManager>();
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (playerNearby &&
            Keyboard.current.tKey.wasPressedThisFrame)
        {
            shopOpen = !shopOpen;
        }

        if (shopOpen &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            shopOpen = false;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            shopOpen = false;
        }
    }

    void SetupStyles()
    {
        if (titleStyle != null)
            return;

        titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 24;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.normal.textColor = gold;

        itemStyle = new GUIStyle(GUI.skin.label);
        itemStyle.fontSize = 17;
        itemStyle.fontStyle = FontStyle.Bold;
        itemStyle.normal.textColor = Color.white;

        smallStyle = new GUIStyle(GUI.skin.label);
        smallStyle.fontSize = 13;
        smallStyle.normal.textColor = Color.white;
    }

    void OnGUI()
    {
        SetupStyles();

        if (playerNearby && !shopOpen)
        {
            DrawPrompt();
        }

        if (!shopOpen)
            return;

        float width = Mathf.Min(600, Screen.width - 20);
        float height = Mathf.Min(500, Screen.height - 20);

        Rect window = new Rect(
            (Screen.width - width) / 2,
            (Screen.height - height) / 2,
            width,
            height
        );

        Color oldColor = GUI.color;

        GUI.color = background;
        GUI.DrawTexture(window, Texture2D.whiteTexture);

        GUI.color = gold;
        GUI.DrawTexture(
            new Rect(window.x, window.y, width, 5),
            Texture2D.whiteTexture
        );

        GUI.color = oldColor;

        GUILayout.BeginArea(new Rect(
            window.x + 20,
            window.y + 15,
            width - 40,
            height - 30
        ));

        GUILayout.Label("FISHING SUPPLY SHOP", titleStyle);
        GUILayout.Label("West Town Fishing Guild", smallStyle);

        GUILayout.Space(10);

        int coins = questManager != null
            ? questManager.GetCoins()
            : 0;

        GUILayout.Label("Your Coins: " + coins, itemStyle);

        GUILayout.Space(15);

        scrollPosition = GUILayout.BeginScrollView(scrollPosition);

        for (int i = 0; i < itemNames.Length; i++)
        {
            GUILayout.BeginVertical(GUI.skin.box);

            GUILayout.Label(itemNames[i], itemStyle);
            GUILayout.Label(descriptions[i], smallStyle);

            GUILayout.Space(5);

            GUILayout.BeginHorizontal();

            GUILayout.Label(
                "Price: " + prices[i] + " coins",
                smallStyle
            );

            if (purchased[i])
            {
                GUILayout.Label("OWNED", smallStyle);
            }
            else
            {
                GUI.enabled = questManager != null
                    && coins >= prices[i];

                if (GUILayout.Button("BUY", GUILayout.Width(85)))
                {
                    BuyItem(i);
                }

                GUI.enabled = true;
            }

            GUILayout.EndHorizontal();
            GUILayout.EndVertical();

            GUILayout.Space(8);
        }

        GUILayout.EndScrollView();

        GUILayout.Space(10);
        GUILayout.Label("Press T or ESC to close the shop", smallStyle);

        GUILayout.EndArea();
    }

    void BuyItem(int index)
    {
        if (purchased[index] || questManager == null)
            return;

        if (questManager.SpendCoins(prices[index]))
        {
            purchased[index] = true;

            AchievementManager achievements =
                FindFirstObjectByType<AchievementManager>();

            if (achievements != null)
                achievements.RegisterPurchase();

            Debug.Log("Purchased: " + itemNames[index]);
        }
    }

    void DrawPrompt()
    {
        float width = 340;
        float height = 75;

        float x = (Screen.width - width) / 2;
        float y = Screen.height - height - 35;

        Color oldColor = GUI.color;

        GUI.color = gold;
        GUI.DrawTexture(
            new Rect(x, y, width, height),
            Texture2D.whiteTexture
        );

        GUI.color = new Color(0.23f, 0.12f, 0.07f);
        GUI.DrawTexture(
            new Rect(x + 4, y + 4, width - 8, height - 8),
            Texture2D.whiteTexture
        );

        GUI.color = oldColor;

        GUIStyle promptStyle = new GUIStyle(GUI.skin.label);
        promptStyle.alignment = TextAnchor.MiddleCenter;
        promptStyle.fontSize = 17;
        promptStyle.fontStyle = FontStyle.Bold;
        promptStyle.normal.textColor = gold;

        GUI.Label(
            new Rect(x + 10, y + 12, width - 20, 50),
            "T - BROWSE FISHING SUPPLIES",
            promptStyle
        );
    }
}
