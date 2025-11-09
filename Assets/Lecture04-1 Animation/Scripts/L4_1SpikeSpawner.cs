using UnityEngine;

/// <summary>
/// 가시(Spike) 프리팹을 생성(spawn)하는 역할을 하는 스크립트입니다. (L4-1 버전)
/// </summary>
public class L4_1SpikeSpawner : MonoBehaviour
{
    // Unity 인스펙터에서 할당할 가시(Spike) 프리팹
    public GameObject SpikePrefab;

    // 가시를 한 번만 생성하기 위한 제어 변수
    private bool canSpawn = true;

    /// <summary>
    /// 게임 시작 시 한 번만 호출되는 초기화 함수입니다.
    /// </summary>
    void Start()
    {
        // 이 스크립트에서는 Start()에서 특별한 초기화 작업을 수행하지 않습니다.
        // (개선 제안: 아래 Update()의 로직을 이곳으로 옮기는 것이 더 효율적입니다.)
    }

    /// <summary>
    /// 매 프레임마다 호출되며, 조건에 따라 가시를 생성합니다.
    /// </summary>
    void Update()
    {
        // canSpawn 변수가 true일 때만 가시를 생성합니다.
        if (canSpawn)
        {
            Debug.Log("Spawner: Spike 생성");

            // SpikePrefab을 바탕으로 새로운 게임 오브젝트(가시)를 생성합니다.
            GameObject spike = Instantiate(SpikePrefab);

            // 새로 생성된 가시의 위치를 이 Spawner 오브젝트의 위치와 동일하게 설정합니다.
            spike.transform.position = transform.position;

            // 가시를 한 번 생성했으므로, canSpawn 변수를 false로 변경하여 더 이상 생성되지 않도록 합니다.
            canSpawn = false;
        }
    }
}