using UnityEngine;

public class EnemyDeath : MonoBehaviour
{
    public float destroyDelay = 0.3f;

    private bool isDead = false;
    private int lastHealth;
    private Health health;
    private Animator anim;

    void Awake()
    {
        health = GetComponent<Health>();
        anim = GetComponentInChildren<Animator>();
    }

    void OnEnable()
    {
        if (health != null)
        {
            lastHealth = health.CurrentHealth;
            health.OnHealthChanged += OnHealthChanged;
            health.OnDeath += Die;
        }
    }

    void OnDisable()
    {
        if (health != null)
        {
            health.OnHealthChanged -= OnHealthChanged;
            health.OnDeath -= Die;
        }
    }

    void OnHealthChanged(int current, int max)
    {
        //Play the hit animation when damaged, but not when dead
        if (current < lastHealth && current > 0 && anim != null)
        {
            anim.SetTrigger("Hit");
        }

        lastHealth = current;
    }

    public void Die()
    {
        //Don't die twice
        if (isDead) return;
        isDead = true;

        //Play the death animation
        if (anim != null)
        {
            anim.SetTrigger("Death");
        }

        //Stop the enemy from chasing or attacking while it dies
        EnemyAI ai = GetComponent<EnemyAI>();
        if (ai != null)
        {
            ai.enabled = false;
        }

        //Turn off the collider so the dying enemy can't be hit again
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }

        //Wait for the animation to finish, then remove the enemy
        Destroy(gameObject, destroyDelay);
    }
}
