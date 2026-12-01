using UnityEngine;
using UnityEngine.Serialization;

// Identifies which mastery upgrade applies to a resource.
public enum HarvestableType
{
    Tree,
    Rock,
    Plant
}

// Handles the health and drops of harvestable objects.
public class HarvestableResource : MonoBehaviour
{
    [Header("Resource Settings")]
    [SerializeField] private HarvestableType resourceType;
    [SerializeField] private int maxHealth = 3;

    [Header("Drop Settings")]
    [FormerlySerializedAs("woodDropPrefab")]
    [SerializeField] private GameObject resourceDropPrefab;
    [SerializeField] private int dropQuantity = 1;
    [SerializeField]
    private Vector2 dropOffset =
        new Vector2(0.5f, 0f);

    private int currentHealth;

    // Allows other scripts to identify the resource type.
    public HarvestableType ResourceType => resourceType;

    void Start()
    {
        currentHealth = maxHealth;
    }

    // Reduces resource health when attacked.
    public void TakeDamage(int damage)
    {
        if (damage <= 0 || currentHealth <= 0)
            return;

        currentHealth -= damage;

        Debug.Log(gameObject.name + " took " + damage +
                  " damage. Remaining HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            Harvest();
        }
    }

    // Spawns the configured resource drops.
    private void Harvest()
    {
        Debug.Log(gameObject.name + " was harvested!");

        if (resourceDropPrefab != null)
        {
            for (int i = 0; i < dropQuantity; i++)
            {
                Vector3 spawnPosition =
                    transform.position + (Vector3)dropOffset;

                Instantiate(
                    resourceDropPrefab,
                    spawnPosition,
                    Quaternion.identity
                );
            }
        }

        Destroy(gameObject);
    }
}