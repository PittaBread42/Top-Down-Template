using UnityEngine;
using TMPro;

public class Health : MonoBehaviour
{
    public int maxHealth = 5;
    private int currentHealth;
    public bool healthChanged = false;
    public bool damageTaken = false;
    public bool healthRegained = false;

    public TMP_Text healthLabel;

    private void Start()
    {
        currentHealth = maxHealth;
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

    public void TakeDamage()
    {
        if (currentHealth > 0)
        {
            currentHealth -= 1;
            healthChanged = true;
            damageTaken = true;
        }
        else if (currentHealth == 0)
        {
            Dead = true;
            // Dead(gameObject);
            Dead = false;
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
  
    // private void Dead(GameObject player)
    // {       
    //     if (Dead == true)
    //     {   
    //         FadeTransition();
    //         player.transform.position = new Vector3(0, -0.5f, 0);
    //     }
    // }  
} 
