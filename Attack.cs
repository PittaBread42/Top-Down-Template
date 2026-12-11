using UnityEngine;

public class Attack : MonoBehaviour
{
    public int power = 2.5;
    public float playerRange = 1.5f;
    private Animator animator;

    void Start()
    {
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

        if (enemyInRange(enemy))
        {
            enemy.Health.Instance.TakeDamage(power);  
        } 
    } 

    bool enemyInRange(GameObjects enemy)
    {
        if (Vector3.Distance(transform.position, enemy.transform.position) <= playerRange)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}           
