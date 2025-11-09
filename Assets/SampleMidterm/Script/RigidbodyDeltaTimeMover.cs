using UnityEngine;

/// <summary>
/// Rigidbody2D를 사용하여 오브젝트를 오른쪽으로 이동시키는 스크립트입니다.
/// FixedUpdate 함수에서 Time.fixedDeltaTime을 사용하여 이동하므로,
/// 물리 연산 주기와 관계없이 일정한 속도로 움직입니다.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))] // 이 스크립트가 추가될 때 Rigidbody2D 컴포넌트가 자동으로 추가되도록 합니다.
public class RigidbodyDeltaTimeMover : MonoBehaviour
{
    // public으로 선언하여 Unity 인스펙터 창에서 이동 속도를 조절할 수 있습니다.
    [Tooltip("오브젝트의 초당 이동 속도를 조절합니다. (물리 연산 주기에 독립적)")]
    public float Speed = 1.0f;

    private Rigidbody2D rb; // 오브젝트에 부착된 Rigidbody2D 컴포넌트 참조

    /// <summary>
    /// 게임 시작 시 한 번 호출되는 초기화 함수입니다.
    /// </summary>
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true; // 오브젝트가 이동 중 회전하지 않도록 고정
        rb.gravityScale = 0; // 중력의 영향을 받지 않도록 설정
    }

    /// <summary>
    /// 물리 연산이 수행될 때마다 일정한 시간 간격으로 호출되는 함수입니다.
    /// </summary>
    void FixedUpdate()
    {
        // Rigidbody2D의 velocity를 직접 설정하여 오브젝트를 오른쪽으로 이동시킵니다.
        // Time.fixedDeltaTime을 곱하여 물리 연산 주기와 관계없이 모든 컴퓨터에서 동일한 속도로 움직이게 합니다.
        rb.linearVelocity = Vector2.right * Speed;
    }
}
