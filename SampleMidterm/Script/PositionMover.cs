using UnityEngine;
using UnityEngine.InputSystem; // 새로운 입력 시스템을 사용하기 위해 필요합니다.

/// <summary>
/// 키보드 화살표 키 입력에 따라 transform.position을 직접 수정하여 오브젝트를 이동시킵니다.
/// 이 방식은 물리 엔진의 영향을 받지 않습니다.
/// </summary>
public class PositionMover : MonoBehaviour
{
    // public으로 선언하여 Unity 인스펙터 창에서 이동 속도를 쉽게 조절할 수 있습니다.
    [Tooltip("오브젝트의 초당 이동 속도를 조절합니다.")]
    public float Speed = 5.0f;

    /// <summary>
    /// 매 프레임마다 호출되는 함수입니다. 게임의 핵심 로직과 입력 처리에 사용됩니다.
    /// </summary>
    void Update()
    {
        // 1. 입력 감지 (Input)
        // ---------------------------------------------------------------------
        // X축(좌우)과 Y축(상하)의 입력 값을 저장할 변수를 만듭니다.
        float moveX = 0f;
        float moveY = 0f;

        // Keyboard.current를 통해 현재 키보드 상태에 접근합니다.
        // isPressed는 키가 눌리고 있는 동안 계속 true를 반환합니다.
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
        // 'transform.position'에 계산된 방향과 속도를 적용하여 오브젝트를 이동시킵니다.
        // Time.deltaTime을 곱하는 이유:
        // Update 함수는 컴퓨터 성능에 따라 호출되는 횟수가 다릅니다.
        // Time.deltaTime은 이전 프레임과 현재 프레임 사이의 시간 간격으로,
        // 이를 곱해주면 컴퓨터 성능과 상관없이 모든 컴퓨터에서 동일한 속도로 움직이게 됩니다.
        transform.position += (Vector3)moveDirection * Speed * Time.deltaTime;
    }
}
