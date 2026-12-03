using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Displays and manages the player's inventory.
// Resource quantities are stored in PlayerData so they
// persist when transitioning between scenes.
public class Inventory : MonoBehaviour
{
    // private TextMeshProUGUI inventoryText;

    [SerializeField] private string[] resources;
    [SerializeField] private GameObject resourceRowPrefab;
    [SerializeField] private GameObject inventoryObject;
    [SerializeField] private GameObject contentObject; //attach the UI "content" child gameobject to this
    private Transform contentTransform; // for adding children
    private bool isInventoryHidden = true;

    private PlayerData playerData;

    void Awake()
    {
        // inventoryText = GetComponent<TextMeshProUGUI>();
        contentTransform = contentObject.transform;

        // Access the shared persistent player data.
        playerData = PlayerData.GetOrCreate();
    }

    void Start()
    {
        RefreshInventory();
    }

    void Update()
    {
        if (Keyboard.current.iKey.wasPressedThisFrame)
        {
            isInventoryHidden = !isInventoryHidden;
            inventoryObject.SetActive(!isInventoryHidden);
        }
    }

    // Updates the inventory display using persistent data.
    // Displays only resources the player currently owns.
    public void RefreshInventory()
    {
        /*Inventory update: First, delete each row under the content gameObject. Then for each resource, add a resource row prefab as a child to content object if one is not there
         already. Update the text on the row's children to specify the resource name and count.
         */
        // inventoryText.text = "";
        
        //delete existing rows
        contentObject.DestroyAllChildren();

        for (int i = 0; i < resources.Length; i++)
        {
            // fetch resource amount
            int amount = playerData.GetResourceAmount(resources[i]);

            // Hide resources with no remaining quantity.
            // if (amount <= 0)
            //     continue;

            // add resourceRow to content
            GameObject newRow = Instantiate(resourceRowPrefab, contentTransform, false);
            
            // use helper to update resource text
            newRow.GetComponent<ResourceRow>().UpdateResourceTextFields(resources[i], amount);
            
            // inventoryText.text += resources[i] + " - "
            //     + amount.ToString() + "\n";
        }
    }

    // Adds or removes resources from the player's inventory.
    public void UpdateInventory(string resource, int amount)
    {
        for (int i = 0; i < resources.Length; i++)
        {
            if (resources[i] == resource)
            {
                playerData.UpdateResource(resource, amount);
                break;
            }
        }

        RefreshInventory();
    }

    // Returns the quantity of a specified resource.
    public int GetResourceAmount(string resource)
    {
        return playerData.GetResourceAmount(resource);
    }

    // Returns the resource names configured in the Inspector.
    public string[] GetResourceNames()
    {
        return resources;
    }

    // Returns a snapshot of the current resource quantities.
    // Used by systems such as tombstone resource recovery.
    public int[] GetResourceCounts()
    {
        int[] resourceCounts = new int[resources.Length];

        for (int i = 0; i < resources.Length; i++)
        {
            resourceCounts[i] =
                playerData.GetResourceAmount(resources[i]);
        }

        return resourceCounts;
    }

    // Sets a resource to a specified quantity.
    public void SetResourceAmount(string resource, int amount)
    {
        for (int i = 0; i < resources.Length; i++)
        {
            if (resources[i] == resource)
            {
                playerData.SetResourceAmount(resource, amount);

                RefreshInventory();
                return;
            }
        }
    }
}