using System.Collections.Generic;

public static class Player_Inventory
{
    // List of fish IDs that the player has in their inventory
    public static readonly List<int> Items = new List<int>();

    // List of gear the player has in their inventory
    public static readonly bool[] PurchasedGear = new bool[7];

    // List of achievements the player has unlocked
    public static readonly bool[] Achievements = new bool[10];
    
}