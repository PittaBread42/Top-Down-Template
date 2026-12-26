using UnityEngine;

public class Attack : MonoBehaviour
{
    public int power = 1;
    public float playerRange = 1.5f;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
        animator.SetBool("isAttacking", false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Attacking();
        }
    }

    public void Attacking()
    {
        animator.SetBool("isAttacking", true);

        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            transform.position,
            playerRange
        );

        foreach (Collider2D enemy in enemies)
        {
            if (enemy.transform.root == transform.root)
            {
                continue;
            }

            if (EnemyInRange(enemy))
            {
                Health health = enemy.GetComponent<Health>();

                if (health != null)
                {
                    health.TakeDamage(power);
                }
            }
        }
    }

    bool EnemyInRange(Collider2D collision)
    {
        Health health = collision.GetComponent<Health>();

        if (health != null && health.currentHealth > 0)
        {
            Debug.Log("Enemy in range!");
            return true;
        }

        return false;
    }

    public void StopAttacking()
    {
        animator.SetBool("isAttacking", false);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, playerRange);
    }
}
