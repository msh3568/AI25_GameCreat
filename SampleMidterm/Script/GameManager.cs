using UnityEngine;
using TMPro; // TextMeshPro UI를 사용하기 위해 필요합니다.
using UnityEngine.SceneManagement; // 씬 관리를 위해 필요합니다.

/// <summary>
/// 똥피하기 게임의 전반적인 게임 상태, 점수, 게임 오버 처리 및 UI 업데이트를 관리하는 스크립트입니다.
/// </summary>
public class GameManager : MonoBehaviour
{
    // 싱글톤 패턴을 위한 인스턴스 (다른 스크립트에서 쉽게 접근할 수 있도록)
    public static GameManager Instance { get; private set; }

    [Header("UI 설정")]
    [Tooltip("점수를 표시할 TextMeshProUGUI 컴포넌트를 여기에 연결하세요.")]
    public TextMeshProUGUI ScoreText;
    [Tooltip("게임 오버 메시지를 표시할 TextMeshProUGUI 컴포넌트를 여기에 연결하세요.")]
    public TextMeshProUGUI GameOverText;
    [Tooltip("재시작 버튼 오브젝트를 여기에 연결하세요.")]
    public GameObject RestartButton;

    [Header("게임 설정")]
    [Tooltip("점수가 증가하는 속도 (초당 점수)")]
    public float ScoreIncreaseRate = 10f;

    private float score = 0f; // 현재 점수
    private bool isGameOver = false; // 게임 오버 상태 여부

    /// <summary>
    /// 스크립트 인스턴스가 로드될 때 호출됩니다. (Start()보다 먼저)
    /// 싱글톤 인스턴스를 설정합니다.
    /// </summary>
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // 이미 인스턴스가 있으면 자신을 파괴하여 중복을 방지합니다.
        }
        else
        {
            Instance = this; // 이 스크립트의 인스턴스를 싱글톤으로 설정합니다.
        }
    }

    /// <summary>
    /// 게임 시작 시 한 번 호출되는 초기화 함수입니다.
    /// </summary>
    void Start()
    {
        score = 0f;
        isGameOver = false;
        UpdateScoreUI(); // 초기 점수 UI 업데이트
        GameOverText.gameObject.SetActive(false); // 게임 오버 텍스트 숨기기
        RestartButton.SetActive(false); // 재시작 버튼 숨기기
    }

    /// <summary>
    /// 매 프레임마다 호출되는 함수입니다.
    /// </summary>
    void Update()
    {
        if (!isGameOver)
        {
            // 게임 중일 때만 점수를 증가시킵니다.
            score += ScoreIncreaseRate * Time.deltaTime;
            UpdateScoreUI(); // 점수 UI 업데이트
        }
        else
        {
            // 게임 오버 상태에서 'R' 키를 누르면 게임 재시작
            if (Input.GetKeyDown(KeyCode.R)) // Input.GetKeyDown은 새로운 입력 시스템과 호환되지 않을 수 있으나, 간단한 키 입력에 사용 가능
            {
                RestartGame();
            }
        }
    }

    /// <summary>
    /// 점수 UI를 업데이트하는 함수입니다.
    /// </summary>
    void UpdateScoreUI()
    {
        if (ScoreText != null)
        {
            ScoreText.text = $"Score: {Mathf.FloorToInt(score)}"; // 점수를 정수로 표시
        }
    }

    /// <summary>
    /// 게임 오버를 처리하는 함수입니다.
    /// </summary>
    public void GameOver()
    {
        if (!isGameOver)
        {
            isGameOver = true;
            Time.timeScale = 0f; // 게임 시간을 멈춰서 모든 움직임을 정지시킵니다.
            Debug.Log($"Game Over! Final Score: {Mathf.FloorToInt(score)}");

            GameOverText.gameObject.SetActive(true); // 게임 오버 텍스트 표시
            RestartButton.SetActive(true); // 재시작 버튼 표시

            // 플레이어 컨트롤러 비활성화 (선택 사항)
            // FindObjectOfType<PoopPlayerController>()?.enabled = false;
            // PoopSpawner 비활성화 (선택 사항)
            // FindObjectOfType<PoopSpawner>()?.enabled = false;
        }
    }

    /// <summary>
    /// 게임을 재시작하는 함수입니다.
    /// </summary>
    public void RestartGame()
    {
        Time.timeScale = 1f; // 게임 시간을 다시 정상으로 돌립니다.
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // 현재 씬을 다시 로드합니다.
    }
}
