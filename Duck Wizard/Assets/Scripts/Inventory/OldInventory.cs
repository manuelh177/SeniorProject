using UnityEngine;
using TMPro;

// Copy of the script for the first version of the inventory.
// Added to fix issues with the upgrade tree.

public class OldInventory : MonoBehaviour
{
        private TextMeshProUGUI inventoryText;
    
        [SerializeField] private string[] resources;
    
        private PlayerData playerData;
    
        void Awake()
        {
            inventoryText = GetComponent<TextMeshProUGUI>();
    
            // Access the shared persistent player data.
            playerData = PlayerData.GetOrCreate();
        }
    
        void Start()
        {
            RefreshInventory();
        }
    
        // Updates the inventory display using persistent data.
        // Displays only resources the player currently owns.
        public void RefreshInventory()
        {
            inventoryText.text = "";
    
            for (int i = 0; i < resources.Length; i++)
            {
                int amount = playerData.GetResourceAmount(resources[i]);
    
                // Hide resources with no remaining quantity.
                if (amount <= 0)
                    continue;
    
                inventoryText.text += resources[i] + " - "
                    + amount.ToString() + "\n";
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
