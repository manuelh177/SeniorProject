using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private int attackEnemy = 50;
    [SerializeField] private float attackCooldown = 0.4f;

    [Header("Skill Upgrades")]
    [SerializeField] private SkillData axeMastery;
    [SerializeField] private SkillData swordMastery;

    [Header("Visual Feedback")]
    [SerializeField] private GameObject attackIndicator;
    [SerializeField] private float indicatorDuration = 0.15f;
    
    [Header("Attack Audio")]
    [SerializeField] private AudioSource peckAudioSource;

    private float nextAttackTime;
    private Health playerHealth;
    private PlayerData playerData;
    private PlayerMovement movement;

    void Awake()
    {
        // Store the player's health component to prevent self-damage.
        playerHealth = GetComponentInParent<Health>();

        // Access the player's purchased skill levels.
        playerData = PlayerData.GetOrCreate();

        movement = GetComponentInParent<PlayerMovement>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) &&
            Time.time >= nextAttackTime)
        {
            Attack();
        }
    }

    void Attack()
    {
        nextAttackTime = Time.time + attackCooldown;

        // Play the pecking sound whenever an attack is performed.
        if (peckAudioSource != null)
        {
            peckAudioSource.Play();
        }

        if (movement != null)
        {
            movement.PlayPeck();
        }

        // Display the attack indicator.
        if (attackIndicator != null)
        {
            StartCoroutine(FlashIndicator());
        }

        // Find all nearby objects within attack range.
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            attackRange
        );

        // Prevent objects with multiple colliders from
        // receiving damage more than once per attack.
        HashSet<HarvestableResource> damagedResources =
            new HashSet<HarvestableResource>();

        HashSet<Health> damagedEnemies =
            new HashSet<Health>();

        foreach (Collider2D hit in hits)
        {
            HarvestableResource resource =
                hit.GetComponentInParent<HarvestableResource>();

            if (resource != null)
            {
                if (damagedResources.Add(resource))
                {
                    AttackResource(resource);
                }

                continue;
            }

            Health enemyHealth =
                hit.GetComponentInParent<Health>();

            if (enemyHealth != null &&
                enemyHealth != playerHealth &&
                !enemyHealth.CompareTag("Player") &&
                damagedEnemies.Add(enemyHealth))
            {
                AttackEnemy(enemyHealth);
            }
        }
    }

    // Handles damage dealt to harvestable resources.
    private void AttackResource(HarvestableResource resource)
    {
        int damage = GetHarvestingDamage(resource.ResourceType);

        resource.TakeDamage(damage);
    }

    // Handles damage dealt to enemies.
    private void AttackEnemy(Health enemyHealth)
    {
        if (enemyHealth.IsDead)
            return;

        int damage = GetCombatDamage();

        enemyHealth.TakeDamage(damage);

        if (enemyHealth.IsDead)
        {
            Debug.Log("Enemy has died and disappeared!");

         //   Destroy(enemyHealth.gameObject);
        }
    }

    // Determines harvesting damage based on resource type
    // and the player's purchased mastery upgrades.
    private int GetHarvestingDamage(HarvestableType resourceType)
    {
        // Axe Mastery only affects trees.
        if (resourceType == HarvestableType.Tree &&
            axeMastery != null)
        {
            int level = playerData.GetSkillLevel(
                axeMastery.skillID);

            return Mathf.RoundToInt(
                axeMastery.GetEffectValue(level, attackDamage));
        }

        // Other resources use the default harvesting damage.
        return attackDamage;
    }

    // Determines combat damage based on the player's
    // purchased Sword Mastery level.
    private int GetCombatDamage()
    {
        if (swordMastery != null)
        {
            int level = playerData.GetSkillLevel(
                swordMastery.skillID);

            return Mathf.RoundToInt(
                swordMastery.GetEffectValue(level, attackEnemy));
        }

        // Use default combat damage if no skill is assigned.
        return attackEnemy;
    }

    IEnumerator FlashIndicator()
    {
        attackIndicator.SetActive(true);

        yield return new WaitForSeconds(indicatorDuration);

        attackIndicator.SetActive(false);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}