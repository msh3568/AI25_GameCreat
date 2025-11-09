using UnityEngine;

/// <summary>
/// 공중에서 떨어지는 원(Circle) 오브젝트가 바닥에 부딪힐 때
/// 납작해졌다가 다시 튀어 오르는 애니메이션을 재생하는 스크립트입니다.
/// Rigidbody2D와 Collider2D를 활용하여 물리적 충돌을 감지합니다.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))] // 이 스크립트가 추가될 때 Rigidbody2D 컴포넌트가 자동으로 추가되도록 합니다.
[RequireComponent(typeof(Collider2D))]  // 이 스크립트가 추가될 때 Collider2D 컴포넌트가 자동으로 추가되도록 합니다.
[RequireComponent(typeof(Animator))]   // 이 스크립트가 추가될 때 Animator 컴포넌트가 자동으로 추가되도록 합니다.
public class BouncingBall : MonoBehaviour
{
    private Animator animator; // 오브젝트에 부착된 Animator 컴포넌트 참조

    /// <summary>
    /// 게임 시작 시 한 번 호출되는 초기화 함수입니다.
    /// </summary>
    void Start()
    {
        // 현재 게임 오브젝트에 부착된 Animator 컴포넌트를 가져와 변수에 할당합니다.
        animator = GetComponent<Animator>();
        // Rigidbody2D의 중력 스케일을 기본값(1)으로 설정하여 공이 떨어지도록 합니다.
        // (Inspector에서 조절 가능)
        GetComponent<Rigidbody2D>().gravityScale = 1f;
    }

    /// <summary>
    /// 다른 Collider2D와 충돌이 시작될 때 호출됩니다.
    /// </summary>
    /// <param name="collision">충돌 정보</param>
    void OnCollisionEnter2D(Collision2D collision)
    {
        // 충돌한 오브젝트의 태그가 "Floor"일 경우 (바닥에 닿았을 때)
        if (collision.gameObject.CompareTag("Floor"))
        {
            Debug.Log("BouncingBall: 바닥과 충돌! 애니메이션 재생.");
            // Animator Controller에 "Bounce"라는 이름의 Trigger 파라미터를 설정하고,
            // 이 파라미터를 트리거하여 납작해졌다가 튀어 오르는 애니메이션을 재생합니다.
            animator.SetTrigger("Bounce");
        }
    }
}
