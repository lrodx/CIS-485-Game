
using UnityEngine;
using UnityEngine.InputSystem;

public class FishingSupplyShop : MonoBehaviour
{
    private bool shopOpen = false;

    public bool IsOpen => shopOpen;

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

    public void OpenShop()
    {
        shopOpen = true;
        scrollPosition = Vector2.zero;
    }

    public void CloseShop()
    {
        shopOpen = false;
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (shopOpen &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseShop();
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
        if (!shopOpen)
            return;

        SetupStyles();

        QuestManager questManager = QuestManager.Instance;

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
        GUILayout.Label("Old Finn's Fishing Supplies", smallStyle);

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
                bool oldEnabled = GUI.enabled;

                GUI.enabled = questManager != null
                    && coins >= prices[i];

                if (GUILayout.Button("BUY", GUILayout.Width(85)))
                {
                    BuyItem(i);

                    if (questManager != null)
                        coins = questManager.GetCoins();
                }

                GUI.enabled = oldEnabled;
            }

            GUILayout.EndHorizontal();
            GUILayout.EndVertical();

            GUILayout.Space(8);
        }

        GUILayout.EndScrollView();

        GUILayout.Space(10);

        if (GUILayout.Button("Close Shop", GUILayout.Height(35)))
            CloseShop();

        GUILayout.Label("Press ESC to close the shop", smallStyle);

        GUILayout.EndArea();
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
}
