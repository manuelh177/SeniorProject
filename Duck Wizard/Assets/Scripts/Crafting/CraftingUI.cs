using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Manages the crafting menu and connects its visual
// elements to the crafting system.
public class CraftingUI : MonoBehaviour
{
    [Header("Crafting System")]
    [SerializeField] private CraftingManager craftingManager;
    [SerializeField] private RecipeData[] recipes;

    [Header("Recipe List")]
    [SerializeField] private Transform recipeListContent;
    [SerializeField] private GameObject recipeButtonPrefab;

    [Header("Recipe Details")]
    [SerializeField] private TextMeshProUGUI recipeNameText;
    [SerializeField] private TextMeshProUGUI recipeTierText;
    [SerializeField] private TextMeshProUGUI recipeDescriptionText;
    [SerializeField] private Image recipeIcon;

    [Header("Material Requirements")]
    [SerializeField] private TextMeshProUGUI requiredMaterialsText;
    [SerializeField] private TextMeshProUGUI craftingStatusText;

    [Header("Crafting Controls")]
    [SerializeField] private TextMeshProUGUI craftingLevelText;
    [SerializeField] private Button craftButton;

    private RecipeData selectedRecipe;

    private void Start()
    {
        craftButton.onClick.AddListener(CraftSelectedRecipe);

        GenerateRecipeButtons();
        RefreshCraftingLevel();

        // Automatically select the first valid recipe.
        foreach (RecipeData recipe in recipes)
        {
            if (recipe != null)
            {
                SelectRecipe(recipe);
                return;
            }
        }

        // Handle an empty recipe list.
        recipeNameText.text = "No recipes available";
        recipeTierText.text = "";
        recipeDescriptionText.text = "";
        requiredMaterialsText.text = "";
        craftingStatusText.text = "";
        recipeIcon.enabled = false;
        craftButton.interactable = false;
    }

    // Creates a button for every configured recipe.
    private void GenerateRecipeButtons()
    {
        foreach (RecipeData recipe in recipes)
        {
            if (recipe == null)
                continue;

            GameObject buttonObject = Instantiate(
                recipeButtonPrefab,
                recipeListContent
            );

            Button button = buttonObject.GetComponent<Button>();

            TextMeshProUGUI buttonText =
                buttonObject.GetComponentInChildren<TextMeshProUGUI>();

            bool unlocked =
                craftingManager.IsRecipeUnlocked(recipe);

            // Locked recipes remain selectable so the player
            // can preview their requirements.
            buttonText.text = unlocked
                ? recipe.recipeName
                : recipe.recipeName + " (Locked)";

            button.onClick.AddListener(
                () => SelectRecipe(recipe)
            );
        }
    }

    // Updates the displayed Crafting Mastery level.
    private void RefreshCraftingLevel()
    {
        int level = craftingManager.GetCraftingLevel();

        craftingLevelText.text =
            "Crafting Mastery: Level " + level + "/5";
    }

    // Selects a recipe and updates the information panels.
    private void SelectRecipe(RecipeData recipe)
    {
        selectedRecipe = recipe;

        RefreshRecipeDetails();
        RefreshMaterials();
    }

    // Displays information about the selected recipe.
    private void RefreshRecipeDetails()
    {
        recipeNameText.text = selectedRecipe.recipeName;

        recipeTierText.text =
            "Tier " + selectedRecipe.requiredLevel +
            " - " + GetTierName(selectedRecipe.requiredLevel);

        recipeDescriptionText.text =
            selectedRecipe.description;

        recipeIcon.sprite = selectedRecipe.itemIcon;
        recipeIcon.enabled = selectedRecipe.itemIcon != null;
        recipeIcon.preserveAspect = true;
    }

    // Converts the recipe level into a readable tier name.
    private string GetTierName(int level)
    {
        switch (level)
        {
            case 1: return "Basic";
            case 2: return "Improved";
            case 3: return "Intermediate";
            case 4: return "Advanced";
            case 5: return "Masterwork";
            default: return "Unknown";
        }
    }

    // Displays only materials required by the selected recipe.
    private void RefreshMaterials()
    {
        if (selectedRecipe == null)
            return;

        StringBuilder materialText = new StringBuilder();

        materialText.AppendLine("Owned / Needed");
        materialText.AppendLine();

        foreach (var cost in
                 craftingManager.GetTotalCosts(selectedRecipe))
        {
            int owned =
                craftingManager.GetMaterialAmount(cost.Key);

            int needed = cost.Value;

            // Green indicates enough materials.
            // Red indicates insufficient materials.
            string color = owned >= needed
                ? "#38743D"
                : "#B42318";

            materialText.AppendLine(
                cost.Key + ": <color=" + color + ">" +
                owned + " / " + needed + "</color>"
            );

            materialText.AppendLine();
        }

        requiredMaterialsText.text = materialText.ToString();

        RefreshCraftingStatus();
    }

    // Updates the status message and Craft button.
    private void RefreshCraftingStatus()
    {
        bool unlocked =
            craftingManager.IsRecipeUnlocked(selectedRecipe);

        bool canCraft =
            craftingManager.CanCraft(selectedRecipe);

        craftButton.interactable = canCraft;

        if (!unlocked)
        {
            craftingStatusText.text =
                "Requires Crafting Mastery Level " +
                selectedRecipe.requiredLevel;

            craftingStatusText.color =
                new Color32(180, 35, 24, 255);
        }
        else if (!canCraft)
        {
            craftingStatusText.text =
                "Insufficient materials";

            craftingStatusText.color =
                new Color32(180, 35, 24, 255);
        }
        else
        {
            craftingStatusText.text =
                "Materials available";

            craftingStatusText.color =
                new Color32(56, 116, 61, 255);
        }
    }

    // Crafts the selected item and refreshes material counts.
    private void CraftSelectedRecipe()
    {
        if (selectedRecipe == null)
            return;

        if (craftingManager.CraftItem(selectedRecipe))
        {
            RefreshMaterials();

            craftingStatusText.text =
                "Crafted " + selectedRecipe.resultAmount +
                " " + selectedRecipe.resultItemName + "!";

            craftingStatusText.color =
                new Color32(56, 116, 61, 255);
        }
        else
        {
            RefreshMaterials();
        }
    }
}