using UnityEngine;
using UnityEngine.InputSystem; // 새로운 입력 시스템을 사용하기 위해 필요합니다.

/// <summary>
/// 키보드 화살표 키 입력에 따라 Rigidbody2D.AddForce를 사용하여 오브젝트에 지속적인 힘을 가해 이동시킵니다.
/// 이 방식은 가속도 기반의 물리적 움직임을 생성하며, 질량과 마찰의 영향을 받습니다.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))] // 이 스크립트가 추가될 때 Rigidbody2D 컴포넌트가 자동으로 추가되도록 합니다.
public class RigidbodyAddForce : MonoBehaviour
{
    // public으로 선언하여 Unity 인스펙터 창에서 힘의 크기를 쉽게 조절할 수 있습니다.
    [Tooltip("오브젝트에 가해지는 힘의 크기를 조절합니다.")]
    public float Speed = 10.0f; // 문제에서 Speed 변수를 요구하므로, 여기서는 힘의 크기로 사용합니다.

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

        // 3. 힘 적용 (Output)
        // ---------------------------------------------------------------------
        // Rigidbody2D.AddForce를 사용하여 오브젝트에 힘을 가합니다.
        // ForceMode2D.Force: 지속적인 힘을 가하여 오브젝트를 가속시킵니다. (가속도형 이동)
        // 오브젝트는 키를 누르는 동안 계속 가속되며, 키를 떼면 마찰에 의해 서서히 멈춥니다.
        rb.AddForce(moveDirection * Speed, ForceMode2D.Force);
    }
}
