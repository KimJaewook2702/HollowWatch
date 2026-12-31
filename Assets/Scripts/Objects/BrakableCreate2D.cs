using UnityEngine;

public class BrakableCreate2D : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 4;
    private EnemyHealth health;
    void Awake()
    {
        health = new EnemyHealth(maxHealth);
    }
    public void TakeDamage(int damage)
    {
        if(health.Defeated())
        {
            return;
        }
        if(damage <= 0)
        {
            return;
        }
        health.TakeDamage(damage);

        if(health.Defeated())
        {
            Destroy(gameObject);
        }
    }
}
