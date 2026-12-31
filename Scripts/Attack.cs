using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class Attack : MonoBehaviour
{
    public int power = 1;
    public float playerRange = 1.5f;
    public bool specials = false; 

    private Animator animator;using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class Attack : MonoBehaviour
{
    public int power = 1;
    public float playerRange = 1.5f;
    public bool specials = false; 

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
            StartCoroutine(Attacking());
        }
    }
   
    IEnumerator Attacking()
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
                Specials special = gameObject.GetComponent<Specials>(); //gameObject?

                if (health != null)
                {
                    if(specials == false)
                    {
                        health.TakeDamage(power);
                    }
                    else
                    {  
                        health.power += special.damage;
                        health.TakeDamage(power);   
                    }
                    
                }
            }
        }

        if(specials == true && specials.playerDamage > 0)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            Health heath = player.GetComponent<Health>(); 
            player.TakeDamage(playerDamage);
        }

        yield return new WaitForSeconds(0.01f);

        animator.SetBool("isAttacking", false);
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
}

    void Start()
    {
        animator = GetComponent<Animator>();
        animator.SetBool("isAttacking", false);
    }
 
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        { 
            StartCoroutine(Attacking());
        }
    }
   
    IEnumerator Attacking()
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
                Specials special = gameObject.GetComponent<Specials>(); //gameObject?

                if (health != null)
                {
                    if(specials == false)
                    {
                        health.TakeDamage(power);
                    }
                    else
                    {  
                        health.power += special.damage;
                        health.TakeDamage(power);   
                    }
                    
                }
            }
        }

        if(specials == true && specials.playerDamage > 0)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            Health heath = player.GetComponent<Health>(); 
            player.TakeDamage(playerDamage);
        }

        yield return new WaitForSeconds(0.01f);

        animator.SetBool("isAttacking", false);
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
}
