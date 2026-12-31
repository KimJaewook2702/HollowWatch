using UnityEngine;

public class EnemyBase2D : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 4;
    private EnemyHealth health;
    protected void InitializeHealth() // health를 초기화 (자식 클래스에서 호출하기 위해 protected로 선언)
    {
        //int randomHealth = Random.Range(minHealth, maxHealth + 1);
        health = new EnemyHealth(maxHealth);
    }

    public virtual void TakeDamage(int damage)
    {
        if(health.Defeated() == true)
        {
            return;
        }
        if(damage <= 0)
        {
            Debug.LogWarning($"잘못된 데미지 값: {damage}");
            return;
        }
        health.TakeDamage(damage);
        Debug.Log($"적 체력 : {health.GetCurrentHP()}");
        if(health.Defeated() == true)
        {
            Debug.Log("적 사망");
            Destroy(gameObject);
            return;
        }
    }
}
