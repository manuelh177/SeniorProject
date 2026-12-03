using UnityEngine;
using UnityEngine.SceneManagement;

public class QuitPopup : MonoBehaviour
{
    public GameObject popupPanel;
    public string mainMenuScene = "mainMenu";

    void Start()
    {
        popupPanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (popupPanel.activeSelf)
            {
                ClosePopup();
            }
            else
            {
                OpenPopup();
            }
        }
    }

    public void OpenPopup()
    {
        popupPanel.SetActive(true);
        Time.timeScale = 0f; //pause the game while the popup is open
    }

    //Back button
    public void ClosePopup()
    {
        popupPanel.SetActive(false);
        Time.timeScale = 1f; //resume
    }

    //Main Menu button:
    public void GoToMainMenu()
    {
        Time.timeScale = 1f; //un pause before changing scenes
        SceneManager.LoadScene(mainMenuScene);
    }
}