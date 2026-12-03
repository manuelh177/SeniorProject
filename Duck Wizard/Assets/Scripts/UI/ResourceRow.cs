using UnityEngine;
using TMPro;

public class ResourceRow : MonoBehaviour
{
    public TextMeshProUGUI resourceName;

    public TextMeshProUGUI resourceCount;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    //helper function to update text of resource row prefabs
    public void UpdateResourceTextFields(string resourceN, int resourceC)
    {
        resourceName.text = resourceN;
        resourceCount.text = "x" + resourceC.ToString();
    }
}
