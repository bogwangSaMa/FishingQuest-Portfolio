using UnityEngine;
using UnityEngine.UI;

public class TensionController : MonoBehaviour
{
    [Header("UI 요소")]
    [SerializeField] private Image tensionBar;

    [Header("수치 설정")]
    [SerializeField] private float tensionDecayPerSecond = 0.1f;   // 시간에 따라 내려가는 속도
    [SerializeField] private float maxTension = 1f;                // 텐션 절대 상한

    private float currentTension = 0f;
    private float gainPerReel = 0f;
    private bool isReeling = false;

    private float tensionGainPerReel = 0f; // 설정만 저장

    // 외부에서 릴 시작 시 tension 상승 속도 설정
    public void StartReeling(float tensionGain)
    {
        isReeling = true;
        tensionGainPerReel = tensionGain;
    }

    public void StopReeling()
    {
        isReeling = false;
    }

    private void Update()
    {
        //Debug.Log($"Tension: {currentTension:F2}, Reeling: {isReeling}");

        if (isReeling)
        {
            // 릴 누르고 있는 동안만 상승
            currentTension += tensionGainPerReel * Time.deltaTime;
        }
        else
        {
            currentTension -= tensionDecayPerSecond * Time.deltaTime;
        }

        currentTension = Mathf.Clamp(currentTension, 0f, maxTension);
        UpdateUI();
    }

    // UI Fill 업데이트
    private void UpdateUI()
    {
        if (tensionBar != null)
        {
            tensionBar.fillAmount = currentTension;
        }
    }

    // 텐션이 최대치 도달 여부 확인
    public bool IsOverloaded()
    {
        return currentTension >= maxTension;
    }

    // 텐션 수치 리셋
    public void ResetTension()
    {
        currentTension = 0f;
        UpdateUI();
    }

    // 현재 tension 수치 반환 (선택)
    public float GetCurrentTension()
    {
        return currentTension;
    }
}
