using UnityEngine;

public class PlayerDamage : MonoBehaviour
{
    private HarmfulDictionary harmDictionary;
    private Health health;

    void Start()
    {
        harmDictionary = FindFirstObjectByType<HarmfulDictionary>();
        health = GetComponent<Health>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (harmDictionary == null || health == null)
        {
            return;
        }

        Harm harm = collision.gameObject.GetComponent<Harm>();

        if (harm != null && harmDictionary.IsHarmful(collision.gameObject))
        {
            health.TakeDamage();
        }
    }
}
