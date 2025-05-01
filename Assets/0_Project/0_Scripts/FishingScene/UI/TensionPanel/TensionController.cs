using UnityEngine;
using UnityEngine.UI;

public class TensionController : MonoBehaviour
{
    [Header("UI 요소")]
    [SerializeField] private Image tensionBar;

    [Header("수치 설정")]
    [SerializeField] private float tensionDecayPerSecond = 0.1f;
    [SerializeField] private float maxTension = 1f;

    private float currentTension = 0f;
    private float tensionGainPerReel = 0f;
    private bool isReeling = false;

    // 새로 추가: 패턴에 따른 배수 (기본 1×)
    private float tensionMultiplier = 1f;

    public static TensionController Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }


    /// <summary>
    /// 외부에서 릴 시작 시 tension 상승 속도 설정
    /// </summary>
    public void StartReeling(float baseGain)
    {
        isReeling = true;
        tensionGainPerReel = baseGain;
    }

    /// <summary>
    /// 릴에서 손 떼기
    /// </summary>
    public void StopReeling()
    {
        isReeling = false;
    }

    private void Update()
    {
        if (isReeling)
        {
            // baseGain × multiplier × Δt
            currentTension += tensionGainPerReel
                              * tensionMultiplier
                              * Time.deltaTime;
        }
        else
        {
            currentTension -= tensionDecayPerSecond * Time.deltaTime;
        }

        currentTension = Mathf.Clamp(currentTension, 0f, maxTension);
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (tensionBar != null)
            tensionBar.fillAmount = currentTension;
    }

    /// <summary>
    /// 패턴 실행 중에 배수를 설정합니다.
    /// </summary>
    public void SetMultiplier(float m)
    {
        tensionMultiplier = m;
    }

    /// <summary>
    /// 배수를 1× (기본)로 되돌립니다.
    /// </summary>
    public void ResetMultiplier()
    {
        tensionMultiplier = 1f;
    }

    public bool IsOverloaded() => currentTension >= maxTension;
    public void ResetTension()
    {
        Debug.Log("텐션 리셋됨");
        currentTension = 0f;
        UpdateUI();
    }
}
