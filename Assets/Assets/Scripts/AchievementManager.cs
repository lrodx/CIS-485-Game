
using UnityEngine;
using UnityEngine.InputSystem;

public class AchievementManager : MonoBehaviour
{
    private bool showMenu = false;
    private int selectedTab = 0;

    private int fishCaught = 0;
    private int coinsEarned = 0;
    private int itemsPurchased = 0;

    private string[] names =
    {
        "First Catch",
        "Getting Hooked",
        "Fishing Rookie",
        "Skilled Fisher",
        "Master Angler",
        "First Payday",
        "Coin Collector",
        "Big Earner",
        "First Purchase",
        "Fishing Enthusiast"
    };

    private string[] descriptions =
    {
        "Catch your first fish",
        "Catch 5 fish",
        "Catch 10 fish",
        "Catch 25 fish",
        "Catch 50 fish",
        "Earn 50 coins",
        "Earn 250 coins",
        "Earn 500 coins",
        "Purchase your first item",
        "Purchase 3 items"
    };

    private int[] targets =
    {
        1, 5, 10, 25, 50,
        50, 250, 500,
        1, 3
    };

    private bool[] unlocked = Player_Inventory.Achievements;

    private string[] rankNames =
    {
        "Bronze Angler",
        "Silver Angler",
        "Gold Angler",
        "Master Angler"
    };

    private int[] rankTargets = { 0, 5, 15, 30 };

    private int currentRank = 0;

    private string notification = "";
    private float notificationUntil = 0f;

    private Vector2 scrollPosition;

    private Color dark = new Color(0.10f, 0.14f, 0.17f);
    private Color panel = new Color(0.17f, 0.22f, 0.24f);
    private Color gold = new Color(0.94f, 0.77f, 0.47f);
    private Color green = new Color(0.35f, 0.68f, 0.49f);

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.hKey.wasPressedThisFrame)
            showMenu = !showMenu;
    }

    public void RegisterFish(int total)
    {
        fishCaught = total;
        CheckAchievements();
        CheckRank();
    }

    public void RegisterCoinsEarned(int amount)
    {
        if (amount <= 0)
            return;

        coinsEarned += amount;
        CheckAchievements();
    }

    public void RegisterPurchase()
    {
        itemsPurchased++;
        CheckAchievements();
    }

    void CheckAchievements()
    {
        for (int i = 0; i < names.Length; i++)
        {
            if (unlocked[i])
                continue;

            if (GetProgress(i) >= targets[i])
            {
                unlocked[i] = true;

                ShowNotification(
                    "ACHIEVEMENT UNLOCKED!",
                    names[i]
                );
            }
        }
    }

    void CheckRank()
    {
        int newRank = 0;

        for (int i = 0; i < rankTargets.Length; i++)
        {
            if (fishCaught >= rankTargets[i])
                newRank = i;
        }

        if (newRank > currentRank)
        {
            currentRank = newRank;

            ShowNotification(
                "GUILD PROMOTION!",
                rankNames[currentRank]
            );
        }
    }

    void ShowNotification(string title, string message)
    {
        notification = title + "\n" + message;
        notificationUntil = Time.time + 4f;

        Debug.Log(notification);
    }

    int GetProgress(int index)
    {
        if (index < 5)
            return fishCaught;

        if (index < 8)
            return coinsEarned;

        return itemsPurchased;
    }

    int CountUnlocked()
    {
        int count = 0;

        foreach (bool value in unlocked)
        {
            if (value)
                count++;
        }

        return count;
    }

    GUIStyle MakeStyle(
        int size,
        Color color,
        bool bold = false)
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = size;
        style.normal.textColor = color;

        if (bold)
            style.fontStyle = FontStyle.Bold;

        return style;
    }

    void DrawRect(Rect rect, Color color)
    {
        Color old = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = old;
    }

    void DrawProgressBar(float progress)
    {
        Rect bar = GUILayoutUtility.GetRect(100, 12);

        DrawRect(bar, new Color(0.25f, 0.30f, 0.32f));

        DrawRect(
            new Rect(
                bar.x,
                bar.y,
                bar.width * Mathf.Clamp01(progress),
                bar.height
            ),
            gold
        );
    }

    void OnGUI()
    {
        if (showMenu)
            DrawMenu();

        if (Time.time < notificationUntil)
            DrawNotification();
    }

    void DrawMenu()
    {
        float width = Mathf.Min(650, Screen.width - 20);
        float height = Mathf.Min(560, Screen.height - 20);

        Rect window = new Rect(
            (Screen.width - width) / 2,
            (Screen.height - height) / 2,
            width,
            height
        );

        DrawRect(window, dark);
        DrawRect(
            new Rect(window.x, window.y, width, 5),
            gold
        );

        GUILayout.BeginArea(new Rect(
            window.x + 20,
            window.y + 15,
            width - 40,
            height - 30
        ));

        GUILayout.Label(
            "ANGLER'S HALL OF FAME",
            MakeStyle(24, gold, true)
        );

        GUILayout.Label(
            "West Town Fishing Guild",
            MakeStyle(13, Color.white)
        );

        GUILayout.Space(12);

        GUILayout.BeginHorizontal();

        GUILayout.Label(
            "Rank: " + rankNames[currentRank],
            MakeStyle(16, gold, true)
        );

        GUILayout.Label(
            "Achievements: " + CountUnlocked() + "/10",
            MakeStyle(16, Color.white)
        );

        GUILayout.EndHorizontal();

        GUILayout.Space(12);

        GUILayout.BeginHorizontal();

        if (GUILayout.Button("ACHIEVEMENTS",
            GUILayout.Height(35)))
        {
            selectedTab = 0;
            scrollPosition = Vector2.zero;
        }

        if (GUILayout.Button("GUILD RANKS",
            GUILayout.Height(35)))
        {
            selectedTab = 1;
            scrollPosition = Vector2.zero;
        }

        GUILayout.EndHorizontal();

        GUILayout.Space(15);

        scrollPosition = GUILayout.BeginScrollView(scrollPosition);

        if (selectedTab == 0)
            DrawAchievements();
        else
            DrawRanks();

        GUILayout.EndScrollView();

        GUILayout.Space(8);

        GUILayout.Label(
            "Press H to close",
            MakeStyle(13, Color.white)
        );

        GUILayout.EndArea();
    }

    void DrawAchievements()
    {
        int count = CountUnlocked();

        GUILayout.Label(
            "Collection Completion: " + (count * 10) + "%",
            MakeStyle(16, gold, true)
        );

        DrawProgressBar(count / 10f);

        GUILayout.Space(12);

        for (int i = 0; i < names.Length; i++)
        {
            GUILayout.BeginVertical(GUI.skin.box);

            GUILayout.Label(
                (unlocked[i] ? "[TROPHY] " : "[LOCKED] ")
                + names[i],
                MakeStyle(17,
                    unlocked[i] ? gold : Color.white,
                    true)
            );

            GUILayout.Label(
                descriptions[i],
                MakeStyle(13, Color.white)
            );

            int progress = Mathf.Min(
                GetProgress(i), targets[i]
            );

            GUILayout.Label(
                progress + " / " + targets[i],
                MakeStyle(13, Color.white)
            );

            DrawProgressBar(
                (float)progress / targets[i]
            );

            GUILayout.EndVertical();
            GUILayout.Space(8);
        }
    }

    void DrawRanks()
    {
        GUILayout.Label(
            "CURRENT GUILD RANK",
            MakeStyle(16, gold, true)
        );

        GUILayout.Label(
            rankNames[currentRank],
            MakeStyle(24, Color.white, true)
        );

        GUILayout.Space(8);

        if (currentRank < rankNames.Length - 1)
        {
            int nextTarget = rankTargets[currentRank + 1];
            int currentTarget = rankTargets[currentRank];

            float progress =
                (float)(fishCaught - currentTarget) /
                (nextTarget - currentTarget);

            GUILayout.Label(
                "Next Promotion: " +
                rankNames[currentRank + 1],
                MakeStyle(15, gold)
            );

            GUILayout.Label(
                fishCaught + " / " + nextTarget + " fish",
                MakeStyle(14, Color.white)
            );

            DrawProgressBar(progress);
        }
        else
        {
            GUILayout.Label(
                "MAXIMUM RANK ACHIEVED!",
                MakeStyle(18, green, true)
            );
        }

        GUILayout.Space(20);

        for (int i = 0; i < rankNames.Length; i++)
        {
            GUILayout.BeginVertical(GUI.skin.box);

            string status = currentRank >= i
                ? "[UNLOCKED]"
                : "[LOCKED]";

            GUILayout.Label(
                status + " " + rankNames[i],
                MakeStyle(18,
                    currentRank >= i ? gold : Color.white,
                    true)
            );

            GUILayout.Label(
                "Requirement: " + rankTargets[i] + " fish",
                MakeStyle(13, Color.white)
            );

            GUILayout.EndVertical();
            GUILayout.Space(8);
        }
    }

    void DrawNotification()
    {
        float width = Mathf.Min(370, Screen.width - 20);

        Rect box = new Rect(
            (Screen.width - width) / 2,
            25,
            width,
            85
        );

        DrawRect(box, new Color(0.22f, 0.13f, 0.05f));
        DrawRect(
            new Rect(box.x, box.y, box.width, 4),
            gold
        );

        GUIStyle style = MakeStyle(18, gold, true);
        style.alignment = TextAnchor.MiddleCenter;
        style.wordWrap = true;

        GUI.Label(
            new Rect(
                box.x + 10,
                box.y + 8,
                box.width - 20,
                box.height - 16
            ),
            notification,
            style
        );
    }
}
