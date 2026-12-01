using UnityEngine;

// Defines a reusable crafting recipe.
// Each recipe is stored as a separate ScriptableObject asset.
[CreateAssetMenu(
    fileName = "NewRecipe",
    menuName = "Crafting/Recipe"
)]
public class RecipeData : ScriptableObject
{
    [Header("Recipe Information")]

    // Unique identifier for the recipe.
    public string recipeID;

    // Name displayed in the crafting menu.
    public string recipeName;

    [TextArea]
    public string description;

    [Header("Requirements")]

    // Minimum Crafting Mastery level required.
    [Range(1, 5)]
    public int requiredLevel = 1;

    // Materials consumed when crafting the item.
    public ResourceCost[] costs;

    [Header("Crafting Result")]

    // Name of the resulting item.
    public string resultItemName;

    // Number of items produced.
    [Min(1)]
    public int resultAmount = 1;

    // Optional image displayed in the crafting menu.
    public Sprite itemIcon;
}