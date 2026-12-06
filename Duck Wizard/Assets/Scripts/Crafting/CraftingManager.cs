using System.Collections.Generic;
using UnityEngine;

// Handles crafting requirements and item production.
public class CraftingManager : MonoBehaviour
{
    [Header("Skill Requirements")]
    [SerializeField] private SkillData craftingMastery;

    private PlayerData playerData;

    private void Awake()
    {
        playerData = PlayerData.GetOrCreate();
    }

    // Returns the player's current Crafting Mastery level.
    public int GetCraftingLevel()
    {
        if (craftingMastery == null)
            return 0;

        return playerData.GetSkillLevel(craftingMastery.skillID);
    }

    // Returns the player's current quantity of a material.
    public int GetMaterialAmount(string resourceName)
    {
        return playerData.GetResourceAmount(resourceName);
    }

    // Checks whether the player has unlocked a recipe.
    public bool IsRecipeUnlocked(RecipeData recipe)
    {
        return recipe != null &&
               GetCraftingLevel() >= recipe.requiredLevel;
    }

    // Combines duplicate material requirements.
    public Dictionary<string, int> GetTotalCosts(RecipeData recipe)
    {
        Dictionary<string, int> totalCosts =
            new Dictionary<string, int>();

        foreach (ResourceCost cost in recipe.costs)
        {
            if (!totalCosts.ContainsKey(cost.resourceName))
                totalCosts[cost.resourceName] = 0;

            totalCosts[cost.resourceName] += cost.amount;
        }

        return totalCosts;
    }

    // Checks skill level and material availability.
    public bool CanCraft(RecipeData recipe)
    {
        if (!IsRecipeUnlocked(recipe))
            return false;

        foreach (var cost in GetTotalCosts(recipe))
        {
            if (GetMaterialAmount(cost.Key) < cost.Value)
                return false;
        }

        return true;
    }

    // Consumes materials and produces the crafted item.
    public bool CraftItem(RecipeData recipe)
    {
        if (!CanCraft(recipe))
            return false;

        // Deduct the required materials.
        foreach (var cost in GetTotalCosts(recipe))
        {
            playerData.UpdateResource(cost.Key, -cost.Value);
        }

        // Store the crafted item in persistent player data.
        playerData.UpdateResource(
            recipe.resultItemName,
            recipe.resultAmount
        );

        Debug.Log("Crafted " + recipe.resultAmount +
                  " " + recipe.resultItemName + "!");

        return true;
    }
    public bool StartCraft(RecipeData recipe)
    {
        if (!CanCraft(recipe))
            return false;

        foreach (var cost in GetTotalCosts(recipe))
        {
            playerData.UpdateResource(cost.Key, -cost.Value);
        }

        return true;
    }
}