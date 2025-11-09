using UnityEngine;

/// <summary>
/// 가시(Spike) 오브젝트의 움직임과 소멸을 처리하는 스크립트입니다.
/// </summary>
public class SpikeAction : MonoBehaviour
{
    // 가시가 왼쪽으로 이동하는 속도
    float speed = 5;

    /// <summary>
    /// 게임 시작 시 한 번만 호출되는 초기화 함수입니다.
    /// </summary>
    void Start()
    {
        // 게임의 목표 프레임 속도를 30으로 설정하여 일관된 실행 환경을 유지하려 시도합니다.
        // (참고: 이 설정은 게임 전체에 영향을 미칩니다.)
        Application.targetFrameRate = 30;
    }

    /// <summary>
    /// 매 프레임마다 호출되며, 가시의 이동을 처리합니다.
    /// </summary>
    void Update()
    {
        // Time.deltaTime을 곱하여 프레임 속도와 관계없이 일정한 속도로 이동하도록 보정합니다.
        float moveVectorX = Time.deltaTime * speed;

        // 현재 위치에서 계산된 거리만큼 왼쪽(X축 음수 방향)으로 오브젝트를 이동시킵니다.
        transform.position = new Vector3(
            transform.position.x - moveVectorX,
            transform.position.y,
            transform.position.z
        );
    }

    /// <summary>
    /// 다른 2D Collider와 충돌이 시작될 때 호출되는 함수입니다.
    /// </summary>
    /// <param name="collision">충돌한 객체의 정보</param>
    void OnCollisionEnter2D(Collision2D collision)
    {
        // 충돌한 오브젝트의 태그가 "SpikeDestroyer"일 경우
        if (collision.gameObject.CompareTag("SpikeDestroyer"))
        {
            // 이 스크립트가 부착된 가시(Spike) 오브젝트를 파괴합니다.
            Destroy(gameObject);
            Debug.Log("Spike: 소멸됨"); // 콘솔에 소멸 로그를 출력합니다.
        }
    }
}