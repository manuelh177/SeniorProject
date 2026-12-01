using UnityEngine;

// Handles the collection of any resource dropped into the world.
public class ResourcePickup : MonoBehaviour
{
    [Header("Resource Settings")]
    [SerializeField] private string resourceName = "Wood";
    [SerializeField] private int amount = 1;

    private Inventory inventory;
    private bool collected = false;

    void Awake()
    {
        inventory = FindAnyObjectByType<Inventory>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Only allow the player to collect the resource.
        if (!other.CompareTag("Player"))
            return;

        // Prevent the same resource from being collected twice.
        if (collected || inventory == null)
            return;

        // Make sure the resource is registered in the inventory.
        if (System.Array.IndexOf(
            inventory.GetResourceNames(), resourceName) < 0)
        {
            Debug.LogWarning(
                "Resource not registered: " + resourceName);
            return;
        }

        collected = true;

        // Add the configured resource and quantity.
        inventory.UpdateInventory(resourceName, amount);

        Debug.Log("Player collected " + amount + " " + resourceName + "!");

        Destroy(gameObject);
    }
}