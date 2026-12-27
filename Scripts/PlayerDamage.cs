using UnityEngine;
using System.Collections;

public class PlayerDamage : MonoBehaviour
{
    private Health health;
    private Rigidbody2D rb;

    [Header("Damage Settings")]
    public float damageCooldown = 1.5f;
    public int damageAmount = 1;

    [Header("Knockback Settings")]
    public float knockbackForce = 8f;

    [Header("Visual Effects")]
    public Color damageColour = Color.red;
    public float flashDuration = 0.2f;

    private Color originalColour;
    private float nextDamageTime;

    void Start()
    {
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
        if (health == null)
            return;

        Harm harm = attacker.GetComponentInParent<Harm>();

        if (harm == null)
            return;

        if (Time.time < nextDamageTime)
            return;

        if (health.dead || health.currentHealth <= 0)
            return;

        health.TakeDamage(damageAmount);

        nextDamageTime = Time.time + damageCooldown;

        ApplyKnockback(harm.transform.position);
    }

    private void ApplyKnockback(Vector3 attackerPosition)
    {
        if (rb == null)
            return;

        Vector2 direction =
            ((Vector2)transform.position -
             (Vector2)attackerPosition).normalized;

        rb.AddForce(
            direction * knockbackForce,
            ForceMode2D.Impulse
        );
    }
}
