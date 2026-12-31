using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField]private EnemyFollow2D enemyPrefab; // 프리팹의 정보를 가져오기 위해서 EnemyFollow2D의 스크립트를 이용
    [SerializeField] private EnemyFollow2D[] enemyPrefabs;
    [SerializeField] private Transform target; // 플레이어를 연결할 변수
    [SerializeField] private float spawnInterval = 2.0f; // 몇 초 마다 적을 생성할지 생성 간격을 저장할 변수

    // 적 랜덤 생성 및 벽 레이더
    [SerializeField] private float minSpawnDistance = 12.0f; // 작은 원(작은 거리 값)
    [SerializeField] private float maxSpawnDistance = 16.0f; // 큰 원(큰 거리 값)
    [SerializeField] private float spawnClearance = 0.75f;  // 플레이어와 겹치는 반경
    [SerializeField] private LayerMask obstacleLayer; // 오버랩 서클에 사용할 레이어 변수
    [SerializeField]private int maxSpawnAttempts = 12; // 검사를 몇 번 진행할 것인지(최대 검사를 진행할 횟수)

    [SerializeField] private float elapsed;

    // Update is called once per frame
    void Update()
    {
        if (enemyPrefabs.Length == 0 || target == null)
        {
            return;
        }

        elapsed += Time.deltaTime; // 업데이트가 호출 되기까지 흐른 시간을 계속 누적, 누적이 되다보면 2초가 될 때가 올 것
        if(elapsed < spawnInterval) // spawnInterval보다 작다면 적이 생성될 시간이 되지 않았다는 것
        {
            return;
        }

        elapsed = 0.0f; // 처음부터 다시 시간을 누적하기 위해 초기화

        // 적 랜덤 생성 및 벽 레이더 (적을 생성하는 코드 바로 위에 추가)
        Vector2 center = target.position; // 플레이어의 현재 포지션을 가져옴
        for(int i=0;i<maxSpawnAttempts;i++) // 최대 검사 횟수(maxSpawnAttempts)만큼
        {
            // 반지름이 1인 원 안에 무작위의 벡터를 가져오는 처리
            Vector2 direction = Random.insideUnitCircle.normalized; // 정규화까지 진행(방향 정보만 가져오기 위해서)
            if(direction == Vector2.zero) // 생성 위치가 제로벡터 (0,0)이면 다음 순서로
            {
                continue;
            }
            float distnace = Random.Range(minSpawnDistance, maxSpawnDistance); // 최소&최대 거리값을 계산 (여기까지가 2번 과정)

            Vector2 offset = direction * distnace; //3번 과정 : 1번에서 뽑아낸 방향, 2번에서 뽑아낸 거리값을 곱함
            Vector2 spawnPosition = center + offset; //4번 과정 : offset 값을 플레이어 위치에 더해줌

            Collider2D obstacle = Physics2D.OverlapCircle(spawnPosition, spawnClearance, obstacleLayer);  // 장애물 검사
            if(obstacle != null) // 장애물이 있다면
            {
                continue; // 적을 생성하면 안 되기 때문에 continue;
            }

            int index = Random.Range(0, enemyPrefabs.Length);  // 0 ~ 개수-1
            EnemyFollow2D enemy = Instantiate(enemyPrefabs[index], spawnPosition, Quaternion.identity);
            // 적을 생성하는 코드를 안 쪽으로..(한 마리를 생성해야 하는데 for문 안에 있기 때문에 적을 여러마리 생성할 가능성이 있음)
            // 적을 생성한 이후 반복문을 빠져나가기. (return 혹은 break)
            // enemy 생성 포지션을 spawnPosition로 수정
            if(enemy != null)
            {
                enemy.target = target; // 적이 추적할 대상의 정보를 셋팅함
            }
            return;
        }

    }

   void OnDrawGizmos() // 디버깅용
    {
        if(target == null)
        {
            return;
        }
        Gizmos.color = Color.yellow; // 아래 원에 대한 색상 지정
        Gizmos.DrawWireSphere(target.position, minSpawnDistance);

        Gizmos.color = Color.cyan; // 아래 원에 대한 색상 지정
        Gizmos.DrawWireSphere(target.position, maxSpawnDistance);
    }
}
