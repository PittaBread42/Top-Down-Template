using System.Collections;
using TMPro;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class Health : MonoBehaviour
{
    public int maxHealth = 5;
    public int currentHealth;
    public bool damageTaken = false;
    public bool healthRegained = false;

    public bool dead = false;
    public bool shield = false;
    private SpriteRenderer spriteRenderer;

    public TMP_Text healthLabel;

    public Color damageColour = Color.red;
    public float flashDuration = 0.2f;

    private Color originalColour;

    private void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        currentHealth = maxHealth;
        UpdateHealth();

        if (spriteRenderer != null)
        {
            originalColour = spriteRenderer.color;
        }
    }

    void Update()
    {
        if (damageTaken == true)
        {
            TakeDamage();
            damageTaken = false;
        }
        else if (healthRegained == true)
        {
            RegainHealth();
            healthRegained = false;
        }
        UpdateHealth();
    }

    public void TakeDamage(int damage = 1)
    {
        if (shield == true)
        {
            shield = false;
            return;
        }

        if (dead)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        UpdateHealth();

        if (currentHealth == 0)
        {
            dead = true;
            Debug.Log(gameObject.name + " has died!");
        }

        if (spriteRenderer != null)
        {
            StartCoroutine(DamageFlash());
        }

        Debug.LogError("Taking damage");
    }

    private IEnumerator DamageFlash()
    {
        spriteRenderer.color = damageColour;

        yield return new WaitForSeconds(flashDuration);

        spriteRenderer.color = originalColour;
    }

    public void RegainHealth(int healthBonus = 1)
    {
        if (currentHealth < maxHealth)
        {
            currentHealth += healthBonus;
            healthRegained = true;
        }
    }

    private void UpdateHealth()
    {
        healthLabel.text = "Health: " + currentHealth;
    }

    //private void Dead(Collider2D collision)
    //{
    //    if (dead == true)
    //    {
    //        if (collision.gameObject.CompareTag("Enemy"))
    //        {
    //            Destroy(collision.gameObject);
    //        }
    //        else if (collision.gameObject.CompareTag("Player"))
    //        {
    //            FadeTranstion fadeTransition = FindFirstObjectByType<FadeTransition>();
    //            fadeTransition.FadeOut();
    //            collision.gameObject = Vector3.zero;
    //        }
    //    }
    //}
}
