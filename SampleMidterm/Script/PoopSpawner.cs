using UnityEngine;

/// <summary>
/// 똥피하기 게임에서 똥(Poop) 오브젝트를 주기적으로 생성하는 스크립트입니다.
/// 화면 상단의 무작위 X 위치에 똥 프리팹을 생성합니다.
/// </summary>
public class PoopSpawner : MonoBehaviour
{
    // Unity 인스펙터에서 할당할 똥 프리팹
    [Tooltip("생성할 똥 프리팹을 여기에 연결하세요.")]
    public GameObject PoopPrefab;

    // 똥 생성 주기 (초)
    [Tooltip("똥이 생성되는 시간 간격 (초)")]
    public float SpawnInterval = 1.0f;

    // 똥이 생성될 X축 최소/최대 범위
    [Tooltip("똥이 생성될 X축의 최소 위치")]
    public float MinSpawnX = -8.0f;
    [Tooltip("똥이 생성될 X축의 최대 위치")]
    public float MaxSpawnX = 8.0f;

    // 똥이 생성될 Y축 위치 (화면 상단)
    [Tooltip("똥이 생성될 Y축 위치 (화면 상단)")]
    public float SpawnY = 5.0f;

    private float timer; // 다음 똥 생성까지 남은 시간을 측정하는 타이머

    /// <summary>
    /// 게임 시작 시 한 번 호출되는 초기화 함수입니다.
    /// </summary>
    void Start()
    {
        timer = SpawnInterval; // 게임 시작 시 바로 똥이 생성되도록 타이머를 초기화합니다.
    }

    /// <summary>
    /// 매 프레임마다 호출되는 함수입니다.
    /// </summary>
    void Update()
    {
        // 타이머를 감소시킵니다.
        timer -= Time.deltaTime;

        // 타이머가 0보다 작거나 같아지면 똥을 생성합니다.
        if (timer <= 0)
        {
            SpawnPoop(); // 똥 생성 함수 호출
            timer = SpawnInterval; // 타이머를 다시 설정하여 다음 생성을 준비합니다.
        }
    }

    /// <summary>
    /// 똥 오브젝트를 생성하는 함수입니다.
    /// </summary>
    void SpawnPoop()
    {
        if (PoopPrefab == null)
        {
            Debug.LogError("PoopSpawner: PoopPrefab이 할당되지 않았습니다!");
            return;
        }

        // 똥이 생성될 무작위 X 위치를 계산합니다.
        float randomX = Random.Range(MinSpawnX, MaxSpawnX);
        Vector3 spawnPosition = new Vector3(randomX, SpawnY, 0);

        // 똥 프리팹을 생성합니다.
        Instantiate(PoopPrefab, spawnPosition, Quaternion.identity);
    }
}
