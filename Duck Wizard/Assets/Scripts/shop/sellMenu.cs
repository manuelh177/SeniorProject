using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class sellMenu : MonoBehaviour
{
    public TMP_Text Welcometxt;   
    public TMP_Text inventorytxt; 

    void Start()
    {
        ShowWelcome();
        ShowItems();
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

    void ShowItems()
    {
        if (inventorytxt == null) return;

        List<string> items = GetItemLines();

        if (items.Count == 0)
        {
            inventorytxt.text = "You have no items!";
            return;
        }

        //One item per line
        inventorytxt.text = string.Join("\n", items);
    }

    //Builds one line for every crafted item the player owns.
    //Crafted items are saved with "(Good)" or "(Poor)" on the end of their name, so new recipes show up here automatically.
    List<string> GetItemLines()
    {
        List<string> lines = new List<string>();

        Dictionary<string, int> everything = PlayerData.GetOrCreate().GetAllResources();

        List<string> names = new List<string>(everything.Keys);
        names.Sort();

        foreach (string itemName in names)
        {
            int owned = everything[itemName];

            if (owned <= 0) continue;

            if (itemName.EndsWith(ItemQuality.GoodTag))
            {
                lines.Add(itemName + " x" + owned + " - " + ItemQuality.GoodPrice + " coins each");
            }
            else if (itemName.EndsWith(ItemQuality.PoorTag))
            {
                lines.Add(itemName + " x" + owned + " - " + ItemQuality.PoorPrice + " coins each");
            }
        }

        return lines;
    }
}