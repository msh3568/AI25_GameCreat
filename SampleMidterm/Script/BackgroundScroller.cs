using UnityEngine;
using UnityEngine.InputSystem; // 새로운 입력 시스템을 사용하기 위해 필요합니다.

/// <summary>
/// 키보드 화살표 키 입력에 따라 배경 텍스처를 슬라이딩(스크롤)시키는 스크립트입니다.
/// Material의 mainTextureOffset을 조작하여 배경이 움직이는 효과를 연출합니다.
/// 디버그 로그를 추가하여 문제 해결을 돕습니다.
/// </summary>
[RequireComponent(typeof(Renderer))] // 이 스크립트가 추가될 때 Renderer 컴포넌트가 자동으로 추가되도록 합니다.
public class BackgroundScroller : MonoBehaviour
{
    // public으로 선언하여 Unity 인스펙터 창에서 스크롤 속도를 조절할 수 있습니다.
    [Tooltip("배경 텍스처의 스크롤 속도를 조절합니다.")]
    public float ScrollSpeed = 0.1f;

    private Material myMaterial; // 오브젝트에 적용된 머티리얼 참조

    /// <summary>
    /// 게임 시작 시 한 번 호출되는 초기화 함수입니다.
    /// </summary>
    void Start()
    {
        myMaterial = GetComponent<Renderer>().material;
        Debug.Log("BackgroundScroller: Start 함수 실행됨.");
        if (myMaterial == null)
        {
            Debug.LogError("BackgroundScroller: Material을 찾을 수 없습니다! Renderer에 Material이 할당되었는지 확인하세요.");
        }
        else
        {
            Debug.Log($"BackgroundScroller: Material '{myMaterial.name}' 할당됨.");
        }
    }

    /// <summary>
    /// 매 프레임마다 호출되는 함수입니다.
    /// </summary>
    void Update()
    {
        // Update 함수가 매 프레임마다 호출되는지 확인 (너무 많은 로그로 인해 주석 처리)
        // Debug.Log("BackgroundScroller: Update 함수 실행 중.");

        float inputX = 0f;
        float inputY = 0f;

        if (Keyboard.current.upArrowKey.isPressed)
        {
            inputY = 1f; // 위쪽 방향
        }
        if (Keyboard.current.downArrowKey.isPressed)
        {
            inputY = -1f; // 아래쪽 방향
        }
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            inputX = -1f; // 왼쪽 방향
        }
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            inputX = 1f; // 오른쪽 방향
        }

        // 입력이 감지되는지 확인
        if (inputX != 0f || inputY != 0f)
        {
            Debug.Log($"BackgroundScroller: 입력 감지됨 - X: {inputX}, Y: {inputY}");
        }

        if (myMaterial != null)
        {
            Vector2 currentOffset = myMaterial.mainTextureOffset;
            float newOffsetX = currentOffset.x + (inputX * ScrollSpeed * Time.deltaTime);
            float newOffsetY = currentOffset.y + (inputY * ScrollSpeed * Time.deltaTime);

            // 계산된 새 오프셋 값 확인
            Debug.Log($"BackgroundScroller: 현재 오프셋: {currentOffset}, 새 오프셋: ({newOffsetX}, {newOffsetY})");

            myMaterial.mainTextureOffset = new Vector2(newOffsetX, newOffsetY);
        }
    }
}