using UnityEngine;

public class EnemyArmored2D : EnemyFollow2D, IDamageable
{
    public override void TakeDamage(int damage)
    {
        if(damage <= 0)
        {
            base.TakeDamage(damage);
            return;
        }
        int armoredDamage = Mathf.Max(1, damage - 1);
        base.TakeDamage(armoredDamage);
    }
    /*public override void TakeDamage(int damage)
    {
        if(damage <= 0)
        {
            base.TakeDamage(damage); // 만약 데미지가 0이면 부모 함수의 if 처리를 진행
            return;
        }

        int actualDamage = Mathf.Max(1, damage - 1); // 데미지 값이 3이면 갑옷을 입은 적은 데미지 1을 뺀 만큼의 데미지를 받음
        base.TakeDamage(actualDamage); // 이어서 부모 함수를 호출해서 값을 넘겨준다.
    }*/
    /*public void TakeDamage(int damage)
    {
        throw new System.NotImplementedException();
    }*/
}
