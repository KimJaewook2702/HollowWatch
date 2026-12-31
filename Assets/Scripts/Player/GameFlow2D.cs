using UnityEngine;
using UnityEngine.SceneManagement;
// 네임스페이스(namespace, 이름 공간)

public class GameFlow2D : MonoBehaviour
{
   [SerializeField] private EnemySpawner enemySpawner;
   [SerializeField] private int maxHealth = 5; // 게임 시작 시 가질 수 있는 플레이어 최대 체력
   [SerializeField] private int contactDamage = 1; // 적에게 받았을 때의 데미지 값
   [SerializeField] private float damageInterval = 1.0f; // 데미지를 받을 시간 간격(1초마다 한 번씩 데미지를 줄 시간 간격)
   [SerializeField] private float survivalTime = 30.0f; // 목표 시간(클리어를 위한 시간임)

    [SerializeField] private int health; // 현재 체력
    [SerializeField] private float nextDamageTime;
    [SerializeField] private float remainingTime; // 남은 시간
    [SerializeField] private bool gameEnded; // 게임이 끝났는지를 확인할 변수
    [SerializeField] private string resultText; // 게임을 클리어 했다면, 결과를 콘솔에 출력할 변수
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1.0f; // 유니티 게임 시간 흐름을 정상적으로 셋팅


        health = maxHealth; // 게임 시작할 때 체력을 최대 체력으로 초기화
        nextDamageTime = Time.time; // 현재 시간. (시간을 초기화)

        remainingTime = survivalTime; // 남은 시간을 저장할 변수에 첫 30초 시간을 저장
        gameEnded = false; // 아직 게임이 끝나지 않았으므로 초기값은 false
        resultText = string.Empty; //게임 시작 단계이기 때문에 아직 아무것도 없는 문자열 저장


    }

    private void OnCollisionEnter2D(Collision2D collision) // 적과 충돌할 때 호출
    {
        TryContactDamage(collision); // 접촉했을 때 데미지를 줘야하므로 TryContactDamage 호출
    }
    private void OnCollisionStay2D(Collision2D collision) // 적과 충돌이 계속 유지되고 있을 때 호출
    {
        TryContactDamage(collision); // 접촉했을 때 데미지를 줘야하므로 TryContactDamage 호출
    }

    private void TryContactDamage(Collision2D collision) // 충돌한 대상을 받기 위해 매개 변수는 Collision2D
    {
        if(gameEnded == true) // 게임이 이미 끝나있다면 데미지를 적용할 필요가 없으므로 메서드를 빠져나감
        {
            return;
        }

        if(collision.gameObject.layer != LayerMask.NameToLayer("Enemy")) // 충돌한 대상의 레이어 정보를 가져오고 레이어가 Enemy인지 확인
        {
            return; // 적이 아니므로 메서드를 빠져나감
        }

        if(Time.time < nextDamageTime) // 아직 데미지를 줄 시간이 안 되었기 때문에 메서드를 빠져나감
        {
            return;
        }

        health = Mathf.Max(0, health - contactDamage); // 둘 중에 더 큰 값을 health 변수에 저장, 만약 데미지를 받고 -가 되어버리면 0이 저장이됨
        nextDamageTime = Time.time + damageInterval;
        if (health <= 0)
        {
            // 사망했으므로 게임 오버 처리
            EndGame("You Lose!!!!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(gameEnded == true) //현재 게임 상태를 체크
        {
            // R 키를 누르면 게임을 재시작 (게임이 종료 상태일때만)
            if (Input.GetKeyDown(KeyCode.R) == true)
            {
                // 게임 재시작 (현재 씬을 재로딩)
                RestartGame();
            }
            return;
        }
        remainingTime = Mathf.Max(0, remainingTime - Time.deltaTime); // remainingTime에서 Time.deltaTime 뺀 값이 0아래로 내려가면 0이 변수 값으로 들어감 
        if(remainingTime <= 0.0f)
        {
            // 승리 처리.
            EndGame("You Win!!!!");
        }
    }
    private void EndGame(string result)
    {
        if(gameEnded == true)
        {
            return;
        }

        gameEnded = true; // 게임이 끝났으므로 true로 설정
        resultText = result; // 콘솔에 출력할 결과 문자를 넣어줌

        // 적용되어 있는 스크립트를 전부 비활성화해서 더이상의 캐릭터 움직임 같은 걸 전부 멈춤
        //GetComponent<PlayerMovement2D>().enabled = false;
        //GetComponent<PlayerAutoAttack>().enabled = false;
        PlayerMovement2D movement = GetComponent<PlayerMovement2D>(); // 컴포넌트를 가져옴
        PlayerAutoAttack attack = GetComponent<PlayerAutoAttack>();
        if(movement != null) // 컴포넌트가 제대로 연결되어 있는지 확인
        {
            movement.enabled = false;
        }
        else if(movement == null)
        {
            Debug.LogWarning("PlayerMovement2D 컴포넌트 참조 연결 실패");
        }

        if (attack != null) // 컴포넌트가 제대로 연결되어 있는지 확인
        {
            attack.enabled = false;
        }
        else if (attack == null)
        {
            Debug.LogWarning("PlayerAutoAttack 컴포넌트 참조 연결 실패");
        }

        // EnemySpawner는 적 플레이어가 가지고 있어서 바로 가져올 수 없기 때문에
        // public EnemySpawner enemySpawner;를 선언해서 가져온다.
        // enemySpawner.enabled = false;
        if (enemySpawner != null)
        {
            enemySpawner.enabled = false;
        }
        else if(enemySpawner == null)
        {
            Debug.LogWarning("EnemySpawner 컴포넌트 참조 연결 실패");
        }
        // 게임상의 시간의 흐름을 멈추게 한다.
        // Time.timeScale의 경우 시간의 흐름을 다시 복구해주기 전 까지 시간이 계속멈춰 있을 것임. 이를 위해 start()에 Time.timeScale = 1.0f를 넣은 것
        Time.timeScale = 0.0f;
    }

    private void RestartGame()
    {
        // 만약을 위해 timeScale을 1로 셋팅
        Time.timeScale = 1.0f;
        // SceneManager.GetActiveScene() 현재 활성화 되어 있는 씬의 정보를 가져오는 메서드
        // SceneManager.LoadScene(SceneManager.GetActiveScene().name); 현재 씬의 이름을 가져온다.

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // 매개변수로는 현재 열려있는 씬의 이름이나 씬의 번호를 전달하면 된다.
    }
    private void OnGUI() // OnGUI는 유니티에서 제공하는 메서드(화면에 UI를 그려줌) 실제로 게임을 만들 때는 잘 안 씀(옜날 방식이기 때문에 임시로 사용)
    {
        GUI.Box(new Rect(12, 12, 220, 60), "HP: " + health + " / " + maxHealth + "\nTime: " + Mathf.CeilToInt(remainingTime));

        if(gameEnded == true)
        {
            GUI.Box(new Rect(12, 80, 220, 48), resultText + "\nPress R to restart");
        }
    }
}
