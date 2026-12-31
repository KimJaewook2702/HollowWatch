using UnityEngine;

public class PlayerMovement2D : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3.0f; // 초당 이동할 변수 값
    [SerializeField] private Rigidbody2D rb; // Rigidbody 2D형의 변수를 추가

    //Update에서 구한 입력 방향을 물리 단계까지 보관하기 위한 변수
    [SerializeField] private Vector2 moveDirection;

    [SerializeField] private Animator animator; // Animator 컴포넌트에 접근하기 위한 변수
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private SpriteRenderer spriteRenderer; // SpriteRenderer를 가져오기 위한 변수 선언
    void Start()
    {
        // 스크립트가 부착되어 있는 오브젝트의 컴포넌트를 가져오는 메서드.
        animator = GetComponent<Animator>(); // GetComponent를 사용해서 이 스크립트가 부착되어 있는 해당 오브젝트의 애니메이터라는 컴포넌트를 가져온다.
        spriteRenderer = GetComponent<SpriteRenderer>(); // SpriteRenderer 컴포넌트를 가져옴
        if(animator == null)
        {
            Debug.LogWarning("Animator 컴포넌트를 찾을 수 없습니다.");
        }
        if(spriteRenderer == null)
        {
            Debug.LogWarning("SpriteRenderer 컴포넌트를 찾을 수 없습니다.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // 위에서 받은 두 값을 하나의 벡터로 보관.
        moveDirection = new Vector2(horizontal, vertical); // x,y를 저장

        // 대각선 이동 시 속도를 보정하기 위해 정규화를 통해 벡터의 길이를 1로 만든다.
        moveDirection = moveDirection.normalized; // 벡터의 정규화

        // Vector2.zero; => x,y가 두 개 다 0인 벡터를 의미(제로벡터) 즉 현재 캐릭터가 움직이고 있지 않다면.
        bool isMoving = moveDirection != Vector2.zero;
        // moveDirection이 0인지 아닌지 체크해서 isMoving에 저장하고 있으므로 이 변수 값을 그대로 넣으면 된다.
        animator.SetBool("isMoving", isMoving);

        if (moveDirection.x < 0.0f) // 왼쪽으로 이동하고 있다면
        {
            spriteRenderer.flipX = true;
        }
        else if(moveDirection.x > 0.0f)
        {
            spriteRenderer.flipX = false;
        }
    }

    private void FixedUpdate()
    {
        // 물리 엔진 기반을 이동할 때는 Time.deltaTime를 곱할 필요가 없다.
        rb.linearVelocity = moveDirection * moveSpeed; // Time.deltaTime을 *하는 경우는 Tranform의 값을 직접 바꾸는 경우에만.
    }
}
