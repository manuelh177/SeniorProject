using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float moveSpeed = 2f;
    public float attackRange = 1.5f;
    public int attackDamage = 10;
    public float attackCooldown = 1.5f;

    public float chaseRange = 3f;

    private float attackTimer;
    private Animator anim;
    private SpriteRenderer sprite;

    void Start()
    {
        anim = GetComponentInChildren<Animator>();
        sprite = GetComponentInChildren<SpriteRenderer>();

        if (player != null)
        {
            Collider2D[] myColliders = GetComponentsInChildren<Collider2D>(true);
            Collider2D[] playerColliders = player.GetComponentsInChildren<Collider2D>(true);

            foreach (Collider2D mine in myColliders)
            {
                foreach (Collider2D theirs in playerColliders)
                {
                    Physics2D.IgnoreCollision(mine, theirs);
                }
            }
        }
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= chaseRange && distance > attackRange)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
        }

        //Face the player
        if (sprite != null)
        {
            sprite.flipX = player.position.x < transform.position.x;
        }

        attackTimer += Time.deltaTime;

        if (distance <= attackRange && attackTimer >= attackCooldown)
        {
            Debug.Log("Enemy attacks Player!");

            //Play the attack animation
            if (anim != null)
            {
                anim.SetTrigger("Attack");
            }

            Health playerHealth = player.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(attackDamage);
            }

            attackTimer = 0f;
        }
    }
}