using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform target;

    private void LateUpdate()
    {
        // 연결하지 않았다면 위치를 바꾸지 않는다.
        if (target == null) return;

        // 플레이어의 월드 좌표와 현재 카메라 좌표를 읽는다.
        Vector3 targetPosition = target.position;
        Vector3 cameraPosition = transform.position;

        transform.position = new Vector3(targetPosition.x, targetPosition.y, cameraPosition.z);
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
