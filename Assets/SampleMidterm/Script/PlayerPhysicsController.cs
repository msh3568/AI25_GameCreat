using UnityEngine;
using UnityEngine.InputSystem; // 새로운 입력 시스템을 사용하기 위해 필요합니다.

/// <summary>
/// Rigidbody2D를 사용하여 물리 기반 플레이어 이동(좌우 이동, 점프)을 제어하고,
/// 다양한 충돌(Trigger, Collision)을 처리하는 스크립트입니다.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))] // 이 스크립트가 추가될 때 Rigidbody2D 컴포넌트가 자동으로 추가되도록 합니다.
[RequireComponent(typeof(Collider2D))]  // 이 스크립트가 추가될 때 Collider2D 컴포넌트가 자동으로 추가되도록 합니다.
public class PlayerPhysicsController : MonoBehaviour
{
    [Header("이동 설정")]
    [Tooltip("좌우 이동 시 가해지는 힘의 크기")]
    public float MoveAcceleration = 100f;
    [Tooltip("최대 수평 이동 속도")]
    public float MaxMovePower = 5f;
    [Tooltip("키를 떼었을 때 속도가 줄어드는 정도")]
    public float LinearDrag = 5f; // Rigidbody2D의 Linear Drag와 유사하게 작동

    [Header("점프 설정")]
    [Tooltip("점프 시 가해지는 힘의 크기")]
    public float JumpAcceleration = 300f;
    [Tooltip("최대 점프 높이 (수직 속도)")]
    public float MaxJumpPower = 7f;

    private Rigidbody2D rb;
    private bool isGrounded = false; // 플레이어가 바닥에 닿아있는지 여부

    /// <summary>
    /// 게임 시작 시 한 번 호출되는 초기화 함수입니다.
    /// </summary>
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true; // 플레이어가 회전하지 않도록 고정
        // Rigidbody2D의 Gravity Scale은 Unity Inspector에서 1.5로 설정해야 합니다.
    }

    /// <summary>
    /// 매 프레임마다 호출됩니다. 주로 입력 감지에 사용됩니다.
    /// </summary>
    void Update()
    {
        // 스페이스바를 눌렀고, 플레이어가 바닥에 닿아있을 때만 점프
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            // 현재 수직 속도를 0으로 초기화하여 일관된 점프 높이를 보장
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            // 위쪽으로 점프 힘을 가합니다.
            rb.AddForce(Vector2.up * JumpAcceleration, ForceMode2D.Impulse);
        }
    }

    /// <summary>
    /// 물리 연산이 수행될 때마다 일정한 시간 간격으로 호출됩니다.
    /// 물리 기반 이동 로직은 FixedUpdate에 구현하는 것이 좋습니다.
    /// </summary>
    void FixedUpdate()
    {
        // 1. 수평 이동 처리
        float horizontalInput = 0f;
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            horizontalInput = -1f;
        }
        else if (Keyboard.current.rightArrowKey.isPressed)
        {
            horizontalInput = 1f;
        }

        // 현재 수평 속도가 최대 속도보다 작을 때만 힘을 가합니다.
        if (Mathf.Abs(rb.linearVelocity.x) < MaxMovePower)
        {
            rb.AddForce(Vector2.right * horizontalInput * MoveAcceleration * Time.fixedDeltaTime, ForceMode2D.Force);
        }

        // 키를 떼면 서서히 멈추도록 감속 처리
        if (horizontalInput == 0f && isGrounded)
        {
            // 현재 속도에 선형 감속을 적용합니다.
            rb.linearVelocity = new Vector2(rb.linearVelocity.x * (1f - LinearDrag * Time.fixedDeltaTime), rb.linearVelocity.y);
            // 속도가 거의 0에 가까워지면 완전히 멈춥니다.
            if (Mathf.Abs(rb.linearVelocity.x) < 0.1f)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            }
        }

        // 최대 점프 속도 제한
        if (rb.linearVelocity.y > MaxJumpPower)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, MaxJumpPower);
        }
    }

    /// <summary>
    /// 다른 Collider2D와 충돌이 시작될 때 호출됩니다. (Is Trigger가 아닌 경우)
    /// </summary>
    /// <param name="collision">충돌 정보</param>
    void OnCollisionEnter2D(Collision2D collision)
    {
        // 바닥 태그를 가진 오브젝트와 충돌했을 때
        if (collision.gameObject.CompareTag("Floor"))
        {
            isGrounded = true;
            Debug.Log("Player: 바닥과 충돌 - 점프 가능");
        }
        // "RedWall" 태그를 가진 오브젝트와 충돌했을 때
        else if (collision.gameObject.CompareTag("RedWall"))
        {
            Debug.Log("Player: 빨간 벽과 충돌 - 뚫고 지나갈 수 없음");
        }
    }

    /// <summary>
    /// 다른 Collider2D와의 충돌이 끝났을 때 호출됩니다.
    /// </summary>
    /// <param name="collision">충돌 정보</param>
    void OnCollisionExit2D(Collision2D collision)
    {
        // 바닥 태그를 가진 오브젝트와의 충돌이 끝났을 때
        if (collision.gameObject.CompareTag("Floor"))
        {
            isGrounded = false;
            Debug.Log("Player: 바닥에서 떨어짐 - 점프 불가");
        }
    }

    /// <summary>
    /// 다른 Collider2D의 Trigger 영역에 진입했을 때 호출됩니다. (Is Trigger가 체크된 경우)
    /// </summary>
    /// <param name="other">Trigger 영역에 진입한 Collider2D</param>
    void OnTriggerEnter2D(Collider2D other)
    {
        // "GreenWall" 태그를 가진 오브젝트의 Trigger 영역에 진입했을 때
        if (other.CompareTag("GreenWall"))
        {
            Debug.Log("Player: 녹색 벽 Trigger 진입 - 뚫고 지나감");
        }
    }
}
