using UnityEngine;

public class Projectille2D : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6.0f;
    [SerializeField] private float lifetime = 2.0f; // 총알이 적이나 벽과 접촉했을 때 총알은 사라져야하기 때문에 일정 시간 후 사라지기 위한 라이프타임
    private Rigidbody2D rb;
    private int damage; // 총알이 적과 접촉했을 때 줄 데미지 값 (총알을 생성할 때 데미지 값을 넣음)
    private bool hasHit; // 총알이 다른 물체(적 혹은 벽 등)와 접촉을 해서 처리가된 투사체인지 기록하기 위한 변수
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    public void Launch(Vector2 direction, int attackDamage) // AutoAttack에서 가져온 정보
    {
        damage = attackDamage;
        rb.linearVelocity = direction.normalized * moveSpeed; // 방향 * 속도
        Destroy(gameObject, lifetime); // lifetime 시간이 지난 후에 파괴하는 예약
    }

    private void OnTriggerEnter2D(Collider2D collision) // 총알은 현재 isTrigger
    {
        if(hasHit == true) // 이미 총알과 충돌을 했다는 것이기 때문에 밖으로 빠져나감
        {
            return;
        }

        // 데미지 처리를 해서는 안 되는 대상인지도 체크를 해야 한다.
        if(collision.gameObject.layer == LayerMask.NameToLayer("Wall") == true)
        {
            hasHit = true; // 벽(특정 물체)과 부딪혔기 때문에 true
            Destroy(gameObject); // 2초후 파괴
            return;
        }

        // 적과 충돌했는지 판별하기 위해 EnemyFollow2D를 가져옴
        IDamageable enemy = collision.gameObject.GetComponent<IDamageable>();
        if(enemy == null)
        {
            return;
        }

        hasHit = true;
        enemy.TakeDamage(damage);
        Destroy(gameObject);
    }
}