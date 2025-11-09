using UnityEngine;
using UnityEngine.InputSystem; // 새로운 입력 시스템을 사용하기 위해 필요합니다.

/// <summary>
/// 게임의 시간 흐름 속도(Time.timeScale)를 제어하는 스크립트입니다.
/// 'T' 키를 누르면 게임 속도가 1.0 (정상 속도)과 0.2 (슬로우 모션) 사이를 전환합니다.
/// </summary>
public class TimeController : MonoBehaviour
{
    // public으로 선언하여 Unity 인스펙터 창에서 초기 시간 배율을 설정할 수 있습니다.
    [Tooltip("게임의 초기 시간 배율을 설정합니다. (1.0 = 정상 속도)")]
    public float InitialTimeScale = 1.0f;

    // 슬로우 모션 시 적용될 시간 배율
    [Tooltip("슬로우 모션 시 적용될 시간 배율 (예: 0.2)")]
    public float SlowMotionTimeScale = 0.2f;

    private bool isSlowMotion = false; // 현재 슬로우 모션 상태인지 여부

    /// <summary>
    /// 게임 시작 시 한 번 호출되는 초기화 함수입니다.
    /// </summary>
    void Start()
    {
        // 게임 시작 시 Time.timeScale을 초기 값으로 설정합니다.
        Time.timeScale = InitialTimeScale;
        isSlowMotion = (InitialTimeScale < 1.0f); // 초기 값이 1.0 미만이면 슬로우 모션으로 간주
        Debug.Log($"TimeController: 게임 시작. Time.timeScale = {Time.timeScale}");
    }

    /// <summary>
    /// 매 프레임마다 호출되는 함수입니다. 주로 입력 감지에 사용됩니다.
    /// </summary>
    void Update()
    {
        // 'T' 키가 눌렸을 때
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            // 슬로우 모션 상태를 전환합니다.
            isSlowMotion = !isSlowMotion;

            if (isSlowMotion)
            {
                Time.timeScale = SlowMotionTimeScale; // 슬로우 모션 적용
                Debug.Log($"TimeController: 슬로우 모션 활성화. Time.timeScale = {Time.timeScale}");
            }
            else
            {
                Time.timeScale = InitialTimeScale; // 정상 속도로 복귀
                Debug.Log($"TimeController: 정상 속도 복귀. Time.timeScale = {Time.timeScale}");
            }
        }
    }

    /// <summary>
    /// 스크립트가 비활성화되거나 파괴될 때 호출됩니다.
    /// </summary>
    void OnDisable()
    {
        // 씬 전환 등으로 스크립트가 비활성화될 때 Time.timeScale을 1.0으로 초기화하여
        // 다른 씬이나 에디터에 영향을 주지 않도록 합니다.
        Time.timeScale = 1.0f;
    }
}
