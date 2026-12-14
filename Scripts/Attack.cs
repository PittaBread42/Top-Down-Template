using UnityEngine;

public class Attack : MonoBehaviour
{
    public int power = 2.5;
    public float playerRange = 1.5f;
    private Animator animator;

    void Start()
    {
        harmDictionary = FindFirstObjectByType<HarmfulDictionary>();
        animator = GetComponent<Animator>();
        animator.SetBool("isAttacking", false);
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {  
            Attack();   
            animator.SetBool("isAttacking", false);
        }
    }  

    public void Attack()
    {
        animator.SetBool("isAttacking", true);

        if (EnemyInRange())
        {
            Health.Instance.TakeDamage(power);
        }   
    }  

    bool EnemyInRange(Collider2D collision) 
    {
        if (collision.gameObject.CompareTag("Player") && collsion.gameObject )
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}           
