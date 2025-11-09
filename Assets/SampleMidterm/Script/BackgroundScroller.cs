using UnityEngine;
using UnityEngine.InputSystem; // 새로운 입력 시스템을 사용하기 위해 필요합니다.

/// <summary>
/// 키보드 화살표 키 입력에 따라 배경 텍스처를 슬라이딩(스크롤)시키는 스크립트입니다.
/// Material의 mainTextureOffset을 조작하여 배경이 움직이는 효과를 연출합니다.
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
        // 현재 게임 오브젝트의 Renderer 컴포넌트에서 머티리얼을 가져와 변수에 할당합니다.
        myMaterial = GetComponent<Renderer>().material;
    }

    /// <summary>
    /// 매 프레임마다 호출되는 함수입니다.
    /// </summary>
    void Update()
    {
        // 1. 입력 감지 (Input)
        // ---------------------------------------------------------------------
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

        // 2. 스크롤 방향 및 속도 계산 (Process)
        // ---------------------------------------------------------------------
        // 현재 텍스처 오프셋을 가져옵니다.
        Vector2 currentOffset = myMaterial.mainTextureOffset;

        // 입력 방향과 속도, Time.deltaTime을 곱하여 새로운 오프셋을 계산합니다.
        // Time.deltaTime을 곱하여 프레임 속도에 독립적인 스크롤을 보장합니다.
        float newOffsetX = currentOffset.x + (inputX * ScrollSpeed * Time.deltaTime);
        float newOffsetY = currentOffset.y + (inputY * ScrollSpeed * Time.deltaTime);

        // 3. 새로운 오프셋 적용 (Output)
        // ---------------------------------------------------------------------
        // 계산된 새로운 오프셋을 머티리얼의 mainTextureOffset에 적용합니다.
        myMaterial.mainTextureOffset = new Vector2(newOffsetX, newOffsetY);
    }
}
