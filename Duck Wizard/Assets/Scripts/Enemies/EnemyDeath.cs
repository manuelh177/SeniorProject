using System.Collections;
using UnityEngine;

public class EnemyDeath : MonoBehaviour
{
    public float destroyDelay = 0.3f; //about the length of the death animation

    public Color hitColor = Color.red; //color the enemy flashes when hit
    public float flashTime = 0.15f;

    private bool isDead = false;
    private Health health;
    private Animator anim;
    private SpriteRenderer sprite;
    private Color originalColor;

    void Awake()
    {
        health = GetComponent<Health>();
        anim = GetComponentInChildren<Animator>();
        sprite = GetComponentInChildren<SpriteRenderer>();

        if (sprite != null)
        {
            originalColor = sprite.color;
        }
    }

    void OnEnable()
    {
        if (health != null)
        {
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

    // Every time the enemy takes damage
    void OnHealthChanged(int current, int max)
    {
        //Play the hit animation, but not if the enemy just died
        if (current > 0)
        {
            if (anim != null)
            {
                anim.SetTrigger("Hit");
            }

            if (sprite != null)
            {
                StopAllCoroutines();
                StartCoroutine(FlashRed());
            }
        }
    }

    IEnumerator FlashRed()
    {
        sprite.color = hitColor;

        yield return new WaitForSeconds(flashTime);

        sprite.color = originalColor;
    }

    public void Die()
    {
        // Don't die twice
        if (isDead) return;
        isDead = true;

        // Play the death animation
        if (anim != null)
        {
            anim.SetTrigger("Death");
        }

        // Stop the enemy from chasing or attacking while it dies
        EnemyAI ai = GetComponent<EnemyAI>();
        if (ai != null)
        {
            ai.enabled = false;
        }

        // Turn off the collider so the dying enemy can't be hit again
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }

        // Wait for the animation to finish, then remove the enemy
        Destroy(gameObject, destroyDelay);
    }
}
