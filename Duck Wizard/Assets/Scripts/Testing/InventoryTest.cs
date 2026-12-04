using UnityEngine;

// Temporary testing tool for adding resources.
public class InventoryTest : MonoBehaviour
{
    public OldInventory inventory;

    [SerializeField] private int amount = 100;

    public void OnClicked()
    {
        // Add the specified amount of every registered resource.
        foreach (string resource in inventory.GetResourceNames())
        {
            inventory.UpdateInventory(resource, amount);
        }
    }
}