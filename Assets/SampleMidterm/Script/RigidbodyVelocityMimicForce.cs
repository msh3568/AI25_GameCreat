using UnityEngine;
using UnityEngine.InputSystem; // 새로운 입력 시스템을 사용하기 위해 필요합니다.

/// <summary>
/// 키보드 화살표 키 입력에 따라 Rigidbody2D.velocity를 사용하여 AddForce와 유사한 가속도 기반 이동을 구현합니다.
/// velocity를 직접 설정하지만, 현재 속도를 목표 속도에 점진적으로 접근시켜 가속 효과를 냅니다.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))] // 이 스크립트가 추가될 때 Rigidbody2D 컴포넌트가 자동으로 추가되도록 합니다.
public class RigidbodyVelocityMimicForce : MonoBehaviour
{
    // public으로 선언하여 Unity 인스펙터 창에서 이동 속도를 쉽게 조절할 수 있습니다.
    [Tooltip("오브젝트의 목표 이동 속도를 조절합니다.")]
    public float Speed = 5.0f; // 문제에서 Speed 변수를 요구하므로, 여기서는 목표 속도로 사용합니다.
    [Tooltip("목표 속도에 도달하는 가속도를 조절합니다.")]
    public float Acceleration = 0.5f; // 가속도를 조절하는 변수

    private Rigidbody2D rb; // 오브젝트에 부착된 Rigidbody2D 컴포넌트 참조

    /// <summary>
    /// 게임 시작 시 한 번 호출되는 초기화 함수입니다.
    /// </summary>
    void Start()
    {
        // 현재 게임 오브젝트에 부착된 Rigidbody2D 컴포넌트를 가져와 변수에 할당합니다.
        rb = GetComponent<Rigidbody2D>();
        // 오브젝트가 이동 중 회전하지 않도록 회전을 고정합니다.
        rb.freezeRotation = true;
    }

    /// <summary>
    /// 물리 연산이 수행될 때마다 일정한 시간 간격으로 호출되는 함수입니다.
    /// 물리 기반 이동 로직은 FixedUpdate에 구현하는 것이 좋습니다.
    /// </summary>
    void FixedUpdate()
    {
        // 1. 입력 감지 (Input)
        // ---------------------------------------------------------------------
        // X축(좌우)과 Y축(상하)의 입력 값을 저장할 변수를 만듭니다.
        float moveX = 0f;
        float moveY = 0f;

        // Keyboard.current를 통해 현재 키보드 상태에 접근합니다.
        if (Keyboard.current.upArrowKey.isPressed)
        {
            moveY = 1f; // 위쪽 방향
        }
        if (Keyboard.current.downArrowKey.isPressed)
        {
            moveY = -1f; // 아래쪽 방향
        }
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            moveX = -1f; // 왼쪽 방향
        }
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            moveX = 1f; // 오른쪽 방향
        }

        // 2. 목표 속도 계산 (Process)
        // ---------------------------------------------------------------------
        // 입력 값을 바탕으로 2D 이동 방향 벡터를 만듭니다.
        // .normalized는 벡터의 크기를 1로 만들어, 대각선으로 이동할 때 속도가 빨라지는 것을 방지합니다.
        Vector2 moveDirection = new Vector2(moveX, moveY).normalized;
        Vector2 targetVelocity = moveDirection * Speed;

        // 3. 속도 점진적 변경 (Output)
        // ---------------------------------------------------------------------
        // Rigidbody2D.velocity를 직접 설정하지만, 현재 속도를 목표 속도에 점진적으로 접근시킵니다.
        // Vector2.Lerp는 두 벡터 사이를 선형 보간합니다.
        // Acceleration * Time.fixedDeltaTime을 사용하여 가속도를 조절하고 물리 연산 주기에 맞춥니다.
        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, targetVelocity, Acceleration * Time.fixedDeltaTime);

        // 만약 입력이 없을 경우, 속도를 0으로 점진적으로 줄여 정지하는 효과를 줍니다.
        if (moveDirection == Vector2.zero)
        {
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, Vector2.zero, Acceleration * Time.fixedDeltaTime);
        }
    }
}
