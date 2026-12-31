using UnityEngine;

public class EnemyHealth
{
    private int currentHp;
    public EnemyHealth(int MAX_HP)
    {
        currentHp = MAX_HP;
    }
    public bool Defeated()
    {
        return currentHp <= 0;
    }
    public int GetCurrentHP()
    {
        return currentHp;
    }
    public void TakeDamage(int damage)
    {
        if(damage <= 0)
        {
            return;
        }
        currentHp = Mathf.Max(0, currentHp - damage);
    }
}
