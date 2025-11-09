using UnityEngine;
using UnityEngine.InputSystem; // 새로운 입력 시스템을 사용하기 위해 필요합니다.

/// <summary>
/// 똥피하기 게임을 위한 플레이어 컨트롤러 스크립트입니다.
/// 키보드 좌우 화살표 키 입력에 따라 Rigidbody2D.velocity를 사용하여 수평 이동을 구현합니다.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))] // 이 스크립트가 추가될 때 Rigidbody2D 컴포넌트가 자동으로 추가되도록 합니다.
public class PoopPlayerController : MonoBehaviour
{
    // public으로 선언하여 Unity 인스펙터 창에서 이동 속도를 쉽게 조절할 수 있습니다.
    [Tooltip("플레이어의 수평 이동 속도를 조절합니다.")]
    public float Speed = 5.0f;

    private Rigidbody2D rb; // 오브젝트에 부착된 Rigidbody2D 컴포넌트 참조

    /// <summary>
    /// 게임 시작 시 한 번 호출되는 초기화 함수입니다.
    /// </summary>
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true; // 플레이어가 회전하지 않도록 고정
        rb.gravityScale = 0;      // 중력의 영향을 받지 않도록 설정 (수평 이동만 필요)
    }

    /// <summary>
    /// 물리 연산이 수행될 때마다 일정한 시간 간격으로 호출되는 함수입니다.
    /// </summary>
    void FixedUpdate()
    {
        // 1. 입력 감지 (Input)
        // ---------------------------------------------------------------------
        float horizontalInput = 0f;

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            horizontalInput = -1f; // 왼쪽 방향
        }
        else if (Keyboard.current.rightArrowKey.isPressed)
        {
            horizontalInput = 1f; // 오른쪽 방향
        }

        // 2. 속도 설정 (Output)
        // ---------------------------------------------------------------------
        // Rigidbody2D의 X축 속도를 입력에 따라 설정하고, Y축 속도는 0으로 유지합니다.
        rb.linearVelocity = new Vector2(horizontalInput * Speed, 0f);
    }
}
