using UnityEngine;
using UnityEngine.SceneManagement;

public class sellMenu : MonoBehaviour
{
    public void goToShop()
    {
        SceneManager.LoadScene("shopScene");
    }
}