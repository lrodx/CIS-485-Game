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