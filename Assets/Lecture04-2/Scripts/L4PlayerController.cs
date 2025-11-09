using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 플레이어의 점프, 색상 변경, 게임 오버 조건을 제어하는 스크립트입니다.
/// 특이한 규칙: 바닥에 두 번째 닿으면 게임 오버됩니다.
/// </summary>
public class L4PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool isJumping = true;
    public float JumpPower = 5.0f;

    // UI 텍스트 오브젝트
    public GameObject text;

    // 게임 오버 상태를 저장하는 변수
    private bool isGameOver = false;
    // 스프라이트의 색상을 변경하기 위한 SpriteRenderer 컴포넌트
    private SpriteRenderer sr;
    // 원래 스프라이트 색상을 저장하기 위한 변수
    private Color originalColor;
    // 바닥에 닿은 횟수를 세는 변수 (1로 시작)
    private int landingCount = 1;

    /// <summary>
    /// 게임 시작 시 호출되는 초기화 함수입니다.
    /// </summary>
    void Start()
    {
        // 필요한 컴포넌트들을 가져와 변수에 할당
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();

        isJumping = true;
        Debug.Log("Player: isJumping = true");

        // 게임 오버 텍스트를 비활성화
        text.SetActive(false);
        // 시작할 때의 스프라이트 색상을 저장
        originalColor = sr.color;
    }

    /// <summary>
    /// 다른 2D Collider와 충돌 시 호출되는 함수입니다.
    /// </summary>
    /// <param name="collision">충돌 정보</param>
    void OnCollisionEnter2D(Collision2D collision)
    {
        // "Floor" 태그를 가진 오브젝트와 충돌했을 때
        if (collision.gameObject.CompareTag("Floor"))
        {
            Debug.Log("Player: Floor와 충돌");
            // 허용된 착지 횟수(1)를 다 사용했는지 확인
            if (landingCount < 1)
            {
                // 착지 횟수를 초과하면 게임 오버
                text.SetActive(true);
                sr.color = Color.red;
                isGameOver = true;
            }
            else
            {
                // 첫 착지 시, 착지 횟수를 1 감소시킴
                landingCount--;
            }
        }

        // "Enemy" 태그를 가진 오브젝트와 충돌했을 때
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // 즉시 게임 오버
            text.SetActive(true);
            sr.color = Color.red;
            isGameOver = true;
        }
    }

    /// <summary>
    /// 매 프레임마다 호출되는 함수입니다.
    /// </summary>
    void Update()
    {
        // 게임 오버 상태가 아닐 때만 조작 가능
        if (!isGameOver)
        {
            // 스페이스바를 눌렀을 때
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                Debug.Log("Player: 점프 (Space Bar Pressed)");
                // 위쪽으로 점프
                rb.linearVelocity = new Vector2(0.0f, JumpPower);
                // 점프하는 순간 색상을 파란색으로 변경
                sr.color = Color.blue;
                isJumping = true;
            }
            else
            {
                // 키를 누르지 않고 있을 때는 원래 색상으로 복귀
                sr.color = originalColor;
            }
        }
    }
}