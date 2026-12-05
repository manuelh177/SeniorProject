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

        //Later, when saving is added, it allows the player's name to appear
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

    // Builds one line of text for each item the player owns.
    // This is the only part that needs the Inventory script.
    List<string> GetItemLines()
    {
        List<string> lines = new List<string>();
        return lines;
    }
}