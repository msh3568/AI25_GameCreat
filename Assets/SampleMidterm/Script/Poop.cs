using UnityEngine;

/// <summary>
/// 똥피하기 게임에서 떨어지는 똥 오브젝트의 동작을 제어하는 스크립트입니다.
/// 플레이어와의 충돌 시 게임 오버를 발생시키고, 화면 밖으로 나갈 경우 스스로 파괴됩니다.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))] // 이 스크립트가 추가될 때 Rigidbody2D 컴포넌트가 자동으로 추가되도록 합니다.
[RequireComponent(typeof(Collider2D))]  // 이 스크립트가 추가될 때 Collider2D 컴포넌트가 자동으로 추가되도록 합니다.
public class Poop : MonoBehaviour
{
    /// <summary>
    /// 다른 Collider2D와 충돌이 시작될 때 호출됩니다.
    /// </summary>
    /// <param name="collision">충돌 정보</param>
    void OnCollisionEnter2D(Collision2D collision)
    {
        // 충돌한 오브젝트의 태그가 "Player"일 경우
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Poop: 플레이어와 충돌! 게임 오버!");
            // GameManager가 있다면 게임 오버 이벤트를 호출할 수 있습니다.
            // GameManager.Instance.GameOver();
            Destroy(gameObject); // 똥 오브젝트 파괴
        }
        // 충돌한 오브젝트의 태그가 "PoopDestroyer"일 경우 (화면 하단)
        else if (collision.gameObject.CompareTag("PoopDestroyer"))
        {
            Debug.Log("Poop: 화면 밖으로 나감. 파괴.");
            Destroy(gameObject); // 똥 오브젝트 파괴
        }
    }
}
