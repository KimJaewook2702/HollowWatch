using UnityEngine;

public class PlayerAutoAttack : MonoBehaviour
{
    [SerializeField]private float attackRange = 2.5f; // 반지름 값
    [SerializeField]private float attackInterval = 1.0f; // 몇 초 마다 한 번 씩 검사할 것인지 시간 값
    [SerializeField]private LayerMask enemyLayer; // 가상의 원을 만들어서 원에 포함된 오브젝트를 검사할 때 어떤 레이어의 오브젝트만 검사할 것인지 그 레이어를 지정하기 위한 변수
    [SerializeField]private float elapsed;
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private Projectille2D projectilePrefab; 
    // Update is called once per frame
    void Update()
    {
        elapsed += Time.deltaTime; // 시간 누적
        if(elapsed >= attackInterval)
        {
            elapsed = 0.0f;
            // 공격 시도.
            Attack();
        }
    }
    private void Attack()
    {
        if(projectilePrefab == null)
        {
            Debug.LogWarning("투사체 프리팹을 참조하고 있지 않음");
            return;
        }

        Vector2 center = transform.position; // 플레이어 중심
        Collider2D[] enemies = Physics2D.OverlapCircleAll(center, attackRange, enemyLayer); // 매개 변수로 플레이어 중심, 반지름, 적으로 지정된 것들을 검사(레이어)                                                                                    // Physics2D.OverlapCircleAll는 콜라이더 2D의 배열을 반환함

        if (enemies.Length == 0)
        {
            return;
        }

        float bestDistance = attackRange; // 2.5f 즉 attackRange의 범위는 검사할 범위인거고 적은 반드시 2.5f 보다 작거나 안쪽에 있을 것.
        Collider2D nearest = null; // 가장 가까운 적의 정보를 저장

        for(int i=0;i<enemies.Length;i++)
        {
            IDamageable enemy = enemies[i].GetComponent<IDamageable>(); // IDamageable 인터페이스를 가져옴 (적이든 상자든 인터페이스를 탑재하고 있다면..)
            if(enemy == null)    // IDamageable 인터페이스를 사용하고 있지 않다면 거리 계산 없이 건너띄기
            {
                continue;
            }
            float distance = Vector2.Distance(center, enemies[i].transform.position); // 거리 매개변수로는 플레이어의 위치와 적의 위치
        
            if(distance <= bestDistance)
            {
                bestDistance = distance; // 다음 순서의 적과 계속해서 비교
                nearest = enemies[i]; // 해당 하는 순서의 적의 Collider를 넣음
            } 
        }
        if(nearest != null)
        {
            // 적의 위치와 플레이어 위치를 이용해서 방향 벡터 계산
            Vector2 direction = (Vector2)nearest.transform.position - center;
            if (direction == Vector2.zero) // 플레이어와 적이 겹쳐있다면 총알 발사X
            {
                return;
            }
            // 총알 프리팹 생성
            Projectille2D projectile = Instantiate(projectilePrefab, center, Quaternion.identity);
            projectile.Launch(direction, attackDamage);
            //EnemyBase2D enemy = nearest.GetComponent<EnemyBase2D>(); // EnemyBase2D를 상속한 모든 종류의 적을 가져옴
        }
    }
}
