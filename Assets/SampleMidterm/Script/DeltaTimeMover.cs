using UnityEngine;

/// <summary>
/// 오브젝트를 오른쪽으로 이동시키는 스크립트입니다.
/// Update 함수에서 Time.deltaTime을 사용하여 이동하므로,
/// 게임의 프레임 속도와 관계없이 일정한 속도로 움직입니다.
/// </summary>
public class DeltaTimeMover : MonoBehaviour
{
    // public으로 선언하여 Unity 인스펙터 창에서 이동 속도를 조절할 수 있습니다.
    [Tooltip("오브젝트의 초당 이동 속도를 조절합니다. (프레임 속도에 독립적)")]
    public float Speed = 1.0f;

    /// <summary>
    /// 매 프레임마다 호출되는 함수입니다.
    /// </summary>
    void Update()
    {
        // transform.Translate를 사용하여 오브젝트를 오른쪽(Vector3.right)으로 이동시킵니다.
        // Time.deltaTime을 곱하여 컴퓨터 성능과 관계없이 모든 컴퓨터에서 동일한 속도로 움직이게 합니다.
        transform.Translate(Vector3.right * Speed * Time.deltaTime);
    }
}
