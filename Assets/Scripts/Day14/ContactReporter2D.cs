using UnityEngine;

public class ContactReporter2D : MonoBehaviour
{
    // 접촉 유지 알림이 호출된 누적 횟수.
    [SerializeField] private int collisionStayCount;
    [SerializeField] private int triggerStayCount;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 충돌 상대의 이름을 출력한다.
        Debug.Log($"OnCllision Enter: {collision.gameObject.name}");
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        // 로그를 매번 출력하지 않고 횟수만 증가시킨다.
        collisionStayCount++;
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        Debug.Log($"OnCollision Exit {collision.gameObject.name}");
        Debug.Log($"OnCollision Stay total {collisionStayCount}");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"OnTrigger Enter: {other.gameObject.name}");
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        triggerStayCount++;
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        Debug.Log($"OnCollision Exit {other.gameObject.name}");
        Debug.Log($"OnCollision Stay total {triggerStayCount}");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
