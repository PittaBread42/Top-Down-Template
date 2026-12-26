using UnityEngine;

public class PlayerDamage : MonoBehaviour
{
    private HarmfulDictionary harmDictionary;
    private Health health;
    private Rigidbody2D rb;

    [Header("Damage Settings")]
    public float damageCooldown = 1.5f;

    [Header("Knockback Settings")]
    public float knockbackForce = 5f;

    private float nextDamageTime;

    void Start()
    {
        harmDictionary = FindFirstObjectByType<HarmfulDictionary>();
        health = GetComponent<Health>();
        rb = GetComponent<Rigidbody2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        TryTakeDamage(collision.gameObject);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        TryTakeDamage(collision.gameObject);
    }

    private void TryTakeDamage(GameObject attacker)
    {
        if (harmDictionary == null || health == null)
            return;

        if (Time.time < nextDamageTime)
            return;

        Harm harm = attacker.GetComponentInParent<Harm>();

        if (harm == null)
            return;

        if (!harmDictionary.IsHarmful(harm.gameObject))
            return;

        if (health.dead || health.currentHealth <= 0)
            return;
        health.TakeDamage();

        nextDamageTime = Time.time + damageCooldown;

        ApplyKnockback(harm.transform.position);
    }

    private void ApplyKnockback(Vector3 attackerPosition)
    {
        if (rb == null)
            return;

        Vector2 direction =
            (transform.position - attackerPosition).normalized;

        rb.AddForce(direction * knockbackForce, ForceMode2D.Impulse);
    }
}
