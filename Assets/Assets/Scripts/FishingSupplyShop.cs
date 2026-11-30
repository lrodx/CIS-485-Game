using UnityEngine;
using UnityEngine.InputSystem;

public class FishingSupplyShop : MonoBehaviour
{
    private bool shopOpen = false;
    public bool IsOpen => shopOpen;

    private int selectedTab = 0; // 0 = Buy, 1 = Sell
    private const float SellRatio = 0.5f;
    private Vector2 scrollPosition;

    private string[] itemNames =
    {
        "Worms (Bait)",
        "Leeches (Bait)",
        "Minnows (Bait)",
        "New Fishing Rod",
        "Deluxe Fishing Rod",
        "Elite Fishing Rod",
        "Bigger Tackle Box"
    };

    private string[] descriptions =
    {
        "Starter bait for catching fish",
        "Enhanced bait for catching fish",
        "Specialty bait for catching fish",
        "A new fishing rod, much better than the old one",
        "This specialty rod is enhanced with *carbon fiber*",
        "I'm not even sure what this rod is made of, but it looks expensive",
        "A box that lets you carry more bait with you"
    };

    private int[] prices = { 0, 25, 50,  200, 500, 1500, 300 };
    private bool[] purchased = new bool[7];

    // Same palette and styles as QuestManager
    private GUIStyle titleStyle;
    private GUIStyle textStyle;
    private GUIStyle smallStyle;
    private GUIStyle buttonStyle;

    private Color background = new Color(0.10f, 0.14f, 0.17f);
    private Color gold = new Color(0.94f, 0.77f, 0.47f);

    public void OpenShop()
    {
        shopOpen = true;
        Pause_Controller.menuOpen = true;
        selectedTab = 0;
        scrollPosition = Vector2.zero;
    }

    public void CloseShop()
    {
        shopOpen = false;
        Pause_Controller.menuOpen = false;
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (shopOpen && Keyboard.current.escapeKey.wasPressedThisFrame)
            CloseShop();
    }

    int GetSellPrice(int index)
    {
        return Mathf.RoundToInt(prices[index] * SellRatio);
    }

    int OwnedCount()
    {
        int count = 0;
        for (int i = 0; i < purchased.Length; i++)
            if (purchased[i]) count++;
        return count;
    }

    void DrawRect(Rect rect, Color color)
    {
        Color old = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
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
        if (!shopOpen)
            return;

        SetupStyles();

        QuestManager questManager = QuestManager.Instance;
        int coins = questManager != null ? questManager.GetCoins() : 0;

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

        GUILayout.Label("FISHING SUPPLY SHOP", titleStyle);
        GUILayout.Label("Old Finn's Fishing Supplies", smallStyle);

        GUILayout.Space(12);

        // Stats row
        GUILayout.BeginHorizontal();
        GUILayout.Label("Coins: " + coins, textStyle);
        GUILayout.Label("Owned: " + OwnedCount() + " / " + itemNames.Length, textStyle);
        GUILayout.EndHorizontal();

        GUILayout.Space(15);

        // Tabs
        GUILayout.BeginHorizontal();
        string[] tabs = { "Buy", "Sell" };
        Color oldBg = GUI.backgroundColor;

        for (int i = 0; i < tabs.Length; i++)
        {
            GUI.backgroundColor = (selectedTab == i) ? gold : Color.white;

            if (GUILayout.Button(tabs[i], buttonStyle, GUILayout.Height(35)))
            {
                selectedTab = i;
                scrollPosition = Vector2.zero;
            }
        }

        GUI.backgroundColor = oldBg;
        GUILayout.EndHorizontal();

        GUILayout.Space(10);

        // Item list
        int buyIndex = -1;
        int sellIndex = -1;

        scrollPosition = GUILayout.BeginScrollView(scrollPosition);

        if (selectedTab == 0)
            buyIndex = DrawBuyList(questManager, coins);
        else
            sellIndex = DrawSellList();

        GUILayout.EndScrollView();

        GUILayout.Space(8);
        GUILayout.Label("ESC = Close Shop", smallStyle);

        GUILayout.EndArea();

        // Apply purchases/sales after layout is finished
        // (changing state mid-layout can cause IMGUI layout errors)
        if (buyIndex >= 0)
            BuyItem(buyIndex);

        if (sellIndex >= 0)
            SellItem(sellIndex);
    }

    // Returns the index of the item whose BUY button was clicked, or -1
    int DrawBuyList(QuestManager questManager, int coins)
    {
        int clicked = -1;

        for (int i = 0; i < itemNames.Length; i++)
        {
            GUILayout.BeginVertical(GUI.skin.box);

            GUILayout.Label(itemNames[i], textStyle);
            GUILayout.Label(descriptions[i], smallStyle);

            GUILayout.Space(5);

            GUILayout.BeginHorizontal();
            GUILayout.Label("Price: " + prices[i] + " coins", smallStyle);

            if (purchased[i])
            {
                GUILayout.Label("OWNED", smallStyle);
            }
            else
            {
                bool oldEnabled = GUI.enabled;
                GUI.enabled = questManager != null && coins >= prices[i];

                if (GUILayout.Button("BUY", buttonStyle, GUILayout.Width(90)))
                    clicked = i;

                GUI.enabled = oldEnabled;
            }

            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
            GUILayout.Space(8);
        }

        return clicked;
    }

    // Returns the index of the item whose SELL button was clicked, or -1
    int DrawSellList()
    {
        int clicked = -1;
        bool anything = false;

        for (int i = 0; i < itemNames.Length; i++)
        {
            if (!purchased[i])
                continue;

            anything = true;

            GUILayout.BeginVertical(GUI.skin.box);

            GUILayout.Label(itemNames[i], textStyle);
            GUILayout.Label(descriptions[i], smallStyle);

            GUILayout.Space(5);

            GUILayout.BeginHorizontal();
            GUILayout.Label("Sell for: " + GetSellPrice(i) + " coins", smallStyle);

            if (GUILayout.Button("SELL", buttonStyle, GUILayout.Width(90)))
                clicked = i;

            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
            GUILayout.Space(8);
        }

        if (!anything)
            GUILayout.Label("You have nothing to sell.", smallStyle);

        return clicked;
    }

    void BuyItem(int index)
    {
        QuestManager questManager = QuestManager.Instance;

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

    void SellItem(int index)
    {
        QuestManager questManager = QuestManager.Instance;

        if (!purchased[index] || questManager == null)
            return;

        purchased[index] = false;
        questManager.AddCoins(GetSellPrice(index));

        Debug.Log("Sold: " + itemNames[index]);
    }
}