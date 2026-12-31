using UnityEngine;

public class PlayerSetupCheck : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(gameObject.name); // gameObject는 현재 이 스크립트가 부착되어 있는 오브젝트를 의미
        Debug.Log(transform.position); // 스크립트가 부착되어 있는 오브젝트의 transform에 접근하기 위해서는 transform이라는 단어를 입력하면 된다. 그리고 transform의 position에도 접근 가능 
        Debug.Log(transform.rotation);
        Debug.Log(transform.localScale); // Unity에서는 Scale이라 되어있지만 코드상에서는 localScale
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
