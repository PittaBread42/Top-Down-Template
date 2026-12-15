using UnityEngine;

public class Attack : MonoBehaviour
{
    private HarmfulDictionary harmDictionary;

    public int power = 2;
    public float playerRange = 1.5f;
    private Animator animator;
    private Collider2D collision;

    void Start()
    {
        harmDictionary = FindFirstObjectByType<HarmfulDictionary>();
        animator = GetComponent<Animator>();
        animator.SetBool("isAttacking", false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Attacking(collision);
            animator.SetBool("isAttacking", false);
        }
    }

    public void Attacking(Collider2D collision)
    {
        animator.SetBool("isAttacking", true);

        if (EnemyInRange(collision))
        {
            Health health = GetComponent<Health>();
            health.TakeDamage(power);
        }
    }

    bool EnemyInRange(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && collision.gameObject.GetComponent<Health>().currentHealth > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
