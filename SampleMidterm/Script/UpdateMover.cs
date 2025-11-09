using UnityEngine;

/// <summary>
/// 오브젝트를 오른쪽으로 이동시키는 스크립트입니다.
/// Update 함수에서 Time.deltaTime을 사용하지 않고 고정된 값으로 이동하므로,
/// 게임의 프레임 속도에 따라 이동 속도가 달라집니다.
/// </summary>
public class UpdateMover : MonoBehaviour
{
    // public으로 선언하여 Unity 인스펙터 창에서 이동 속도를 조절할 수 있습니다.
    [Tooltip("오브젝트의 초당 이동 속도를 조절합니다. (프레임 속도에 따라 실제 이동 속도 변화)")]
    public float Speed = 1.0f;

    /// <summary>
    /// 매 프레임마다 호출되는 함수입니다.
    /// </summary>
    void Update()
    {
        // transform.Translate를 사용하여 오브젝트를 오른쪽(Vector3.right)으로 이동시킵니다.
        // Time.deltaTime을 곱하지 않았으므로, 프레임 속도가 높으면 더 빠르게, 낮으면 더 느리게 움직입니다.
        transform.Translate(Vector3.right * Speed);
    }
}
