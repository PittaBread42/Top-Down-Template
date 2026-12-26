using UnityEngine;
using TMPro;
using UnityEngine.Rendering;

public class Health : MonoBehaviour
{
    public int maxHealth = 5;
    public int currentHealth;
    public bool damageTaken = false;
    public bool healthRegained = false;

    public bool dead;

    public TMP_Text healthLabel;

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealth();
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
    }

    public void RegainHealth()
    {
        if (currentHealth < maxHealth)
        {
            currentHealth += 1;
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
