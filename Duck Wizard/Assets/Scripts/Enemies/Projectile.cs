using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 6f;
    public float lifetime = 3f; //destroyed after this many seconds if it hits nothing

    private Vector2 direction;
    private int damage;

    //Called by the enemy right after it creates the projectile
    public void Setup(Vector2 shootDirection, int projectileDamage)
    {
        direction = shootDirection;
        damage = projectileDamage;

        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Health hit = other.GetComponentInParent<Health>();

        if (hit != null)
        {
            //Only the player gets hurt. Enemies are ignored.
            if (hit.CompareTag("Player"))
            {
                hit.TakeDamage(damage);
                Destroy(gameObject);
            }

            return;
        }

        if (!other.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}