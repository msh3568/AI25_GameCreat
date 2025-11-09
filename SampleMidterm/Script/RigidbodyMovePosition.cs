using UnityEngine;
using UnityEngine.InputSystem; // 새로운 입력 시스템을 사용하기 위해 필요합니다.

/// <summary>
/// 키보드 화살표 키 입력에 따라 Rigidbody2D.MovePosition을 사용하여 오브젝트를 이동시킵니다.
/// 이 방식은 물리 엔진을 통해 오브젝트를 이동시키므로, 물리 연산 타이밍(FixedUpdate)에 맞춰야 합니다.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))] // 이 스크립트가 추가될 때 Rigidbody2D 컴포넌트가 자동으로 추가되도록 합니다.
public class RigidbodyMovePosition : MonoBehaviour
{
    // public으로 선언하여 Unity 인스펙터 창에서 이동 속도를 쉽게 조절할 수 있습니다.
    [Tooltip("오브젝트의 초당 이동 속도를 조절합니다.")]
    public float Speed = 5.0f;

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

        // 2. 이동 방향 계산 (Process)
        // ---------------------------------------------------------------------
        // 입력 값을 바탕으로 2D 이동 방향 벡터를 만듭니다.
        // .normalized는 벡터의 크기를 1로 만들어, 대각선으로 이동할 때 속도가 빨라지는 것을 방지합니다.
        Vector2 moveDirection = new Vector2(moveX, moveY).normalized;

        // 3. 위치 업데이트 (Output)
        // ---------------------------------------------------------------------
        // Rigidbody2D.MovePosition을 사용하여 오브젝트를 이동시킵니다.
        // 이 함수는 Rigidbody의 위치를 다음 물리 스텝의 목표 위치로 설정합니다.
        // Time.fixedDeltaTime을 곱하는 이유:
        // FixedUpdate는 일정한 시간 간격(fixedDeltaTime)으로 호출되므로,
        // 이를 곱해주면 물리 연산 주기와 상관없이 일정한 속도로 움직이게 됩니다.
        Vector2 targetPosition = rb.position + moveDirection * Speed * Time.fixedDeltaTime;
        rb.MovePosition(targetPosition);
    }
}
