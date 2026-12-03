using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float moveSpeed = 2f;
    public float attackRange = 2f;
    public int attackDamage = 10;
    public float attackCooldown = 1.5f;

    public float chaseRange = 4f;

    public GameObject projectilePrefab; 

    public bool hasRunAnimation = false; //checks for run animatio

    private float attackTimer;
    private Animator anim;
    private SpriteRenderer sprite;

    void Start()
    {
        anim = GetComponentInChildren<Animator>();
        sprite = GetComponentInChildren<SpriteRenderer>();

        // Let the enemy pass through the player, but still hit walls
        if (player != null)
        {
            Collider2D[] myColliders = GetComponentsInChildren<Collider2D>(true);
            Collider2D[] playerColliders = player.GetComponentsInChildren<Collider2D>(true);

            foreach (Collider2D enemySprite in myColliders)
            {
                foreach (Collider2D playerSprite in playerColliders)
                {
                    Physics2D.IgnoreCollision(enemySprite, playerSprite);
                }
            }
        }
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        bool isMoving = distance <= chaseRange && distance > attackRange;

        if (isMoving)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
        }

        //Play the run animation while chasing, idle when stopped
        if (hasRunAnimation && anim != null)
        {
            anim.SetBool("Run", isMoving);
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

            Attack();

            attackTimer = 0f;
        }
    }

    void Attack()
    {
        //If no projectile assigned, hurt the player directly
        if (projectilePrefab == null)
        {
            Health playerHealth = player.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(attackDamage);
            }

            return;
        }

        Vector2 direction = (player.position - transform.position).normalized;

        GameObject shot = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        shot.SetActive(true);

        Projectile projectile = shot.GetComponent<Projectile>();
        if (projectile != null)
        {
            projectile.Setup(direction, attackDamage);
        }
    }
}
