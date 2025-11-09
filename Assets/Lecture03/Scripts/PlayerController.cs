using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 플레이어의 움직임, 점프, 충돌 처리를 담당하는 스크립트입니다.
/// </summary>
/// <remarks>
/// 이 스크립트가 적용된 게임 오브젝트에는 Rigidbody2D와 Collider2D 컴포넌트가 반드시 필요합니다.
/// 바닥(Floor)과 적(Enemy) 오브젝트에는 각각 "Floor", "Enemy" 태그가 설정되어 있어야 합니다.
/// </remarks>
public class PlayerController : MonoBehaviour
{
    // 물리 효과를 제어하기 위한 Rigidbody2D 컴포넌트
    private Rigidbody2D rb;

    // 플레이어의 점프 상태를 확인하는 변수 (true: 점프 중, false: 지상)
    private bool isJumping = true;

    // 점프의 세기를 조절하는 변수 (public으로 선언하여 Unity 인스펙터에서 값을 수정할 수 있음)
    public float JumpPower = 10.0f;

    // "Game Over"와 같은 UI 텍스트를 표시하기 위한 게임 오브젝트
    public GameObject text;

    /// <summary>
    /// 게임 시작 시 한 번만 호출되는 초기화 함수입니다.
    /// </summary>
    void Start()
    {
        // 현재 게임 오브젝트에 부착된 Rigidbody2D 컴포넌트를 가져와 rb 변수에 할당
        rb = GetComponent<Rigidbody2D>();

        // 게임 시작 시 공중에 떠 있는 상태로 가정
        isJumping = true;
        Debug.Log("Player: isJumping = true");

        // 게임 오버 텍스트를 비활성화하여 시작 시에는 보이지 않게 함
        text.SetActive(false);
    }

    /// <summary>
    /// 다른 2D Collider와 충돌이 시작될 때 호출되는 함수입니다.
    /// </summary>
    /// <param name="collision">충돌한 객체의 정보</param>
    void OnCollisionEnter2D(Collision2D collision)
    {
        // 충돌한 객체의 태그가 "Floor"일 경우 (바닥에 닿았을 때)
        if (collision.gameObject.CompareTag("Floor"))
        {
            Debug.Log("Player: Floor와 충돌");
            // 점프 상태를 false로 변경하여 다시 점프할 수 있게 함
            isJumping = false;
            Debug.Log("Player: isJumping = false");
        }

        // 충돌한 객체의 태그가 "Enemy"일 경우 (적과 충돌했을 때)
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // 게임 오버 텍스트를 활성화하여 화면에 표시
            text.SetActive(true);
        }
    }

    /// <summary>
    /// 매 프레임마다 호출되는 함수로, 주로 입력 처리를 담당합니다.
    /// </summary>
    void Update()
    {
        // 스페이스바가 눌렸고, 현재 점프 중이 아닐 때
        if (Keyboard.current.spaceKey.wasPressedThisFrame && !isJumping)
        {
            Debug.Log("Player: 점프 (Space Bar Pressed)");
            // Rigidbody2D의 속도를 변경하여 위쪽(Y축)으로 힘을 가함 (점프)
            rb.linearVelocity = new Vector2(0.0f, JumpPower);
            // 점프 상태를 true로 변경하여 연속 점프를 방지
            isJumping = true;
            Debug.Log("Player: isJumping = true");
        }
    }
}