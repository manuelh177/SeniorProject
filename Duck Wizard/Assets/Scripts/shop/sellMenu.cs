using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class sellMenu : MonoBehaviour
{
    public TMP_Text Welcometxt;
    public TMP_Text inventorytxt; 
    public TMP_Text coinstxt;    
    public Transform itemList;  

    public float rowHeight = 60f;
    public float rowFontSize = 32f;

    //Coins are stored in PlayerData
    const string coinName = "Coins";

    void Start()
    {
        ShowWelcome();
        SetupLayout();
        RefreshScreen();
    }

    public void goToShop()
    {
        SceneManager.LoadScene("shopScene");
    }

    void ShowWelcome()
    {
        if (Welcometxt == null) return;

        //When saving is added, it will add the player's name to the shop
        string playerName = PlayerPrefs.GetString("PlayerName", "");

        if (playerName == "")
        {
            Welcometxt.text = "Welcome to the shop!";
        }
        else
        {
            Welcometxt.text = "Welcome to " + playerName + "'s shop!";
        }
    }

    //Makes the item buttons stack in a column
    void SetupLayout()
    {
        if (itemList == null) return;

        VerticalLayoutGroup layout = itemList.GetComponent<VerticalLayoutGroup>();

        if (layout == null)
        {
            layout = itemList.gameObject.AddComponent<VerticalLayoutGroup>();
        }

        layout.spacing = 10f;
        layout.childAlignment = TextAnchor.UpperLeft;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
    }

    // pdates the coin counter and rebuilds the list of items
    void RefreshScreen()
    {
        PlayerData playerData = PlayerData.GetOrCreate();

        if (coinstxt != null)
        {
            coinstxt.text = "Coins: " + playerData.GetResourceAmount(coinName);
        }

        if (itemList == null) return;

        // Remove the old buttons
        foreach (Transform child in itemList)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        //Crafted items are saved with "(Good)" or "(Poor)" on the end of their name,
        Dictionary<string, int> everything = playerData.GetAllResources();

        List<string> names = new List<string>(everything.Keys);
        names.Sort();

        int rowCount = 0;

        foreach (string itemName in names)
        {
            int owned = everything[itemName];

            if (owned <= 0) continue;

            if (itemName.EndsWith(ItemQuality.GoodTag))
            {
                CreateRow(itemName, owned, ItemQuality.GoodPrice);
                rowCount++;
            }
            else if (itemName.EndsWith(ItemQuality.PoorTag))
            {
                CreateRow(itemName, owned, ItemQuality.PoorPrice);
                rowCount++;
            }
        }

        if (inventorytxt != null)
        {
            inventorytxt.text = rowCount == 0 ? "You have no items!" : "";
        }
    }

    //Creates one clickable button for an item
    void CreateRow(string itemName, int owned, int price)
    {
        GameObject row = new GameObject(itemName + " button", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
        row.transform.SetParent(itemList, false);

        row.GetComponent<LayoutElement>().preferredHeight = rowHeight;

        Button button = row.GetComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = new Color(1f, 1f, 1f, 0.12f);
        colors.highlightedColor = new Color(1f, 1f, 1f, 0.3f);
        colors.pressedColor = new Color(1f, 1f, 1f, 0.5f);
        button.colors = colors;

        GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(row.transform, false);

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.text = itemName + " x" + owned + "  -  " + price + " coins";
        text.fontSize = rowFontSize;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.raycastTarget = false;

        RectTransform textRect = text.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(15f, 0f);
        textRect.offsetMax = new Vector2(-15f, 0f);

        button.onClick.AddListener(() => SellOne(itemName, price));
    }

    //Sells one of the clicked item
    void SellOne(string itemName, int price)
    {
        PlayerData playerData = PlayerData.GetOrCreate();

        if (playerData.GetResourceAmount(itemName) <= 0) return;

        playerData.UpdateResource(itemName, -1);
        playerData.UpdateResource(coinName, price);

        RefreshScreen();
    }
}