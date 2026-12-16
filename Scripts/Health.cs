using UnityEngine;
using TMPro;

public class Health : MonoBehaviour
{
    public int maxHealth = 5;
    public int currentHealth;
    public bool healthChanged = false;
    public bool damageTaken = false;
    public bool healthRegained = false;
    public bool dead = false;

    public TMP_Text healthLabel;

    private void Start() 
    {
        currentHealth = maxHealth;
        UpdateHealth(); 
    }

    void Update()
    {
        if (healthChanged == true)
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
    } 

    public void TakeDamage(int power)
    {
        if (currentHealth > 0)
        {
            currentHealth -= power;
            healthChanged = true;
            damageTaken = true;
        } 
        else if (currentHealth == 0) 
        {    
            dead = true;
            Dead(collision);
            dead = false; 
        }
        
    }

    public void RegainHealth()
    {
        if (currentHealth <= maxHealth)
        {
            currentHealth += 1;
            healthChanged = true;
            healthRegained = true;
        }
    }

    private void UpdateHealth()
    {
        healthLabel.text = currentHealth.ToString();
    } 
  
    private void Dead(Collider2D collision)
    {       
        if (dead == true)
        {   
            if (collision.gameObject.CompareTag("Enemy"))
            {
                Destroy(collision.gameObject);
            }
            else if (collision.gameObject.CompareTag("Player"))
            {
                FadeTranstion fadeTransition = FindObjectOfType<FadeTransition>();
                fadeTransition.FadeOut();
                collision.gameObject = Vector3.zero;
            }
        }
    }  
}  
