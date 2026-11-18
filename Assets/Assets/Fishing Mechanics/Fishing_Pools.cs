using UnityEngine;
using System.Collections.Generic;

// This is a comprehensive list of all fish and their related sprite name:
// (All sprite names will be "Fishing icons 16x16_(Z)" where (Z) is the sprite number) (F) = freshwater, (S) = saltwater
// 0: Koi (f), 1: Goldfish (f), 2: Betta (s), 3: Carp (f), 4: Catfish (f), 5: Sea Bass (s)
// 6: Red Snapper (s), 7: Tuna (s), 8: Marlin (s), 9: Mahi Mahi (s), 10: Garfish (f), 11: Chub (f) 
// 12: Bluegill (f), 13: Perch (f), 14: Tilapia (s), 15: Angelfish (s), 16: Pink Salmon (f,s), 17: Sturgeon (f)
// 18: Pike (f), 19: Mako Shark (s), 20: Manta Ray (s), 21: Puffer Fish (s), 22: Anchovy (s), 23: Mackerel (s)
// 24: Eel (s), 25: Rainbow Trout (f), 26: Bream (f), 27: Clownfish (s), 28: Lionfish (s), 29: Angler (s)
// 30: Seahorse (s), 31: Starfish (s), 32: Frog (f), 33: Snapping Turtle (f), 34: Hermit Crab (s), 35: Spiral Shell (s)
// 36: Conch Shell (s), 37: Oyster (s), 38: Clam (s), 39: Pearl (s), 40: Lobster (s), 41: Crayfish (f) 
// 42: Shrimp (s), 43: Crab (s), 44: Octopus (s), 45: Squid (s), 46: Jellyfish (s), 47: Sea Slug (s)

public class Fishing_Pools : MonoBehaviour
{

    public static readonly IReadOnlyList<int> Pond_Day = new List<int>
    {
        0, 1, 3, 10, 11, 12, 13, 16, 18, 25, 26, 33
    };

    public static readonly IReadOnlyList<int> Pond_Night = new List<int>
    {
        3, 4, 10, 26, 32, 33
    };

    public static readonly IReadOnlyList<int> River_Day = new List<int>
    {
        3, 10, 11, 12, 16, 26
    };

    public static readonly IReadOnlyList<int> River_Night = new List<int>
    {
        3, 4, 10, 16, 17, 26, 41
    };

    public static readonly IReadOnlyList<int> Beach_Day = new List<int>
    {
        2, 5, 7, 8, 9, 14, 15, 16, 19, 20, 21, 22, 23, 27, 30, 31, 35, 36, 37, 38, 39, 46
    };

    public static readonly IReadOnlyList<int> Beach_Night = new List<int>
    {
        5, 6, 16, 19, 21, 24, 28, 29, 31, 34, 35, 36, 37, 38, 39, 40, 42, 43, 44, 45, 46, 47
    };

    public static readonly IReadOnlyList<int> Saltwater = new List<int>
    {
        2, 5, 6, 7, 8, 9, 14, 15, 16, 19, 20, 21, 22, 23, 24, 27, 28,
        29, 30, 31, 34, 35, 36, 37, 38, 39, 40, 42, 43, 44, 45, 46, 47
    };

     public static string SpriteName(int id) => $"fishing icons 16x16_{id}";

     public static string GetRandomFish(string scene)
    {
        if (scene == "Pond")
        {
            if (Scene_Change_Data.is_night == false)
            {
                int id = Fishing_Pools.Pond_Day[Random.Range(0, Fishing_Pools.Pond_Day.Count)];
                string spriteName = Fishing_Pools.SpriteName(id);
                return spriteName;
            } else if (Scene_Change_Data.is_night == true)
            {
                int id = Fishing_Pools.Pond_Night[Random.Range(0, Fishing_Pools.Pond_Night.Count)];
                string spriteName = Fishing_Pools.SpriteName(id);
                return spriteName;
            } else
            {
                return "Broken pond";
            }
        } else if (scene == "West_Town")
        {
            if (Scene_Change_Data.is_night == false)
            {
                int id = Fishing_Pools.River_Day[Random.Range(0, Fishing_Pools.River_Day.Count)];
                string spriteName = Fishing_Pools.SpriteName(id);
                return spriteName;
            } else if (Scene_Change_Data.is_night == true)
            {
                int id = Fishing_Pools.River_Night[Random.Range(0, Fishing_Pools.River_Night.Count)];
                string spriteName = Fishing_Pools.SpriteName(id);
                return spriteName;
            } else
            {
                return "Broken river";
            }
        } else if (scene == "Beach")
        {
            if (Scene_Change_Data.is_night == false)
            {
                int id = Fishing_Pools.Beach_Day[Random.Range(0, Fishing_Pools.Beach_Day.Count)];
                string spriteName = Fishing_Pools.SpriteName(id);
                return spriteName;
            } else if (Scene_Change_Data.is_night == true)
            {
                int id = Fishing_Pools.Beach_Night[Random.Range(0, Fishing_Pools.Beach_Night.Count)];
                string spriteName = Fishing_Pools.SpriteName(id);
                return spriteName;
            } else
            {
                return "Broken beach";
            }
        } else
        {
            return "Broken scene";
        }
    }
}
