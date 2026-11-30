using System.Collections.Generic;
using UnityEngine;

public static class FishDatabase
{
    public static readonly string[] Names =
    {
        "Koi", "Goldfish", "Betta", "Carp", "Catfish", "Sea Bass",
        "Red Snapper", "Tuna", "Marlin", "Mahi Mahi", "Garfish", "Chub",
        "Bluegill", "Perch", "Tilapia", "Angelfish", "Pink Salmon", "Sturgeon",
        "Pike", "Mako Shark", "Manta Ray", "Puffer Fish", "Anchovy", "Mackerel",
        "Eel", "Rainbow Trout", "Bream", "Clownfish", "Lionfish", "Angler",
        "Seahorse", "Starfish", "Frog", "Snapping Turtle", "Hermit Crab", "Spiral Shell",
        "Conch Shell", "Oyster", "Clam", "Pearl", "Lobster", "Crayfish",
        "Shrimp", "Crab", "Octopus", "Squid", "Jellyfish", "Sea Slug"
    };

    public static readonly int[] Prices =
{
    40, 8, 12, 10, 15, 20,
    22, 35, 80, 30, 14, 6,
    6, 8, 9, 25, 18, 60,
    24, 90, 100, 28, 4, 10,
    26, 16, 8, 22, 45, 55,
    50, 12, 5, 38, 10, 7,
    20, 15, 9, 120, 48, 14,
    8, 16, 42, 18, 20, 11
};

public static int GetPrice(int id)
{
    return (id >= 0 && id < Prices.Length) ? Prices[id] : 1;
}

    static Dictionary<string, Sprite> lookup;

    public static Sprite GetSprite(int id)
    {
        if (lookup == null)
        {
            lookup = new Dictionary<string, Sprite>(System.StringComparer.OrdinalIgnoreCase);
            foreach (Sprite s in Resources.LoadAll<Sprite>("fishing icons 16x16"))
                lookup[s.name] = s;
        }
        lookup.TryGetValue(Fishing_Pools.SpriteName(id), out Sprite sprite);
        return sprite;
    }
}