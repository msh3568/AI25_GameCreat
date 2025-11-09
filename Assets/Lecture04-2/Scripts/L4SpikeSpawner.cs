using UnityEngine;

/// <summary>
/// 주기적으로 위아래 한 쌍의 가시(Spike)를 생성하여 장애물 벽을 만드는 스크립트입니다.
/// 가시 사이의 간격은 무작위로 생성되어 플레이어가 통과해야 하는 경로를 만듭니다.
/// </summary>
public class L4SpikeSpawner : MonoBehaviour
{
    // 생성할 가시의 프리팹
    public GameObject SpikePrefab;

    // 시간 간격을 측정하여 생성 주기를 제어하는 타이머
    private float timeTrigger = 0;

    // 생성될 가시 쌍의 중심 Y좌표. 이전 위치를 기반으로 다음 위치가 결정됩니다.
    private float currentCenter = 0;

    /// <summary>
    /// 게임 시작 시 호출되는 초기화 함수입니다.
    /// </summary>
    void Start()
    {
        // 타이머 초기화
        timeTrigger = 0;
    }

    /// <summary>
    /// 매 프레임마다 호출되며, 가시 생성 로직을 처리합니다.
    /// </summary>
    void Update()
    {
        // 이전 생성 후 지난 시간을 누적
        timeTrigger += Time.deltaTime;

        // 생성 주기(0.2초)를 넘겼는지 확인
        if (timeTrigger > 0.2f)
        {
            // 유효한 생성 위치를 찾았는지 확인하는 플래그
            bool check = false;
            
            // 유효한 위치를 찾을 때까지 반복
            while (!check)
            {
                // 다음 간격의 중심을 현재 중심에서 약간 위아래로 무작위 변경
                float centerOffset = Random.Range(-0.5f, 0.5f);
                // 위아래 가시 사이의 간격 (절반 넓이)
                float gapWidth = Random.Range(2.5f, 3f);

                // 새로운 중심점이 화면 범위(-3.3 ~ 5) 내에 있는지 확인
                if (currentCenter + centerOffset >= -3.3f && currentCenter + centerOffset <= 5f)
                {
                    // 유효한 위치이므로 플래그를 true로 설정하여 루프 탈출
                    check = true;
                    // 현재 중심 위치를 업데이트
                    currentCenter += centerOffset;

                    Debug.Log("Spawner: Spike 생성");
                    // 위쪽 가시와 아래쪽 가시를 하나씩 생성
                    GameObject spikeTop = Instantiate(SpikePrefab);
                    GameObject spikeBottom = Instantiate(SpikePrefab);

                    // 생성된 가시들의 위치를 설정
                    // Spawner의 X 위치, 계산된 Y 위치에 배치
                    spikeTop.transform.position = new Vector3(transform.position.x, currentCenter + gapWidth, 0);
                    spikeBottom.transform.position = new Vector3(transform.position.x, currentCenter - gapWidth, 0);
                    
                    // 생성 주기를 제어하기 위해 타이머를 리셋
                    timeTrigger = 0;
                }
            }
        }
    }
}