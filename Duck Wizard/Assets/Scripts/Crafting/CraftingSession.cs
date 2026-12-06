using UnityEngine;
public static class CraftingSession
{
    public static string itemName = "";
    public static int amount = 1;
}

public static class ItemQuality
{
    public const string GoodTag = " (Good)";
    public const string PoorTag = " (Poor)";

    public const float GoodAccuracy = 0.6f; //60% accuracy needed for good quality

    public const int GoodPrice = 5;
    public const int PoorPrice = 2;
}