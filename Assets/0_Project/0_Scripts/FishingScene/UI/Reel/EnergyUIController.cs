using UnityEngine;
using UnityEngine.UI;

public class EnergyUIController : MonoBehaviour
{
    [Header("UI 요소")]
    [SerializeField] private Image energyFillImage; // 하나의 이미지 (Filled, Radial 360)

    [Header("에너지 설정")]
    [SerializeField] private float maxEnergy = 3f;
    [SerializeField] private float energyPerSecond = 1f;

    private float currentEnergy = 0f;

    private void Update()
    {
        if (!isActiveAndEnabled)
        {
            Debug.Log(" - 비활성 상태입니다.");
            return;
        }
    }

    // 외부에서 릴을 감는 정도에 따라 호출
    public void UpdateEnergyByReeling(float reelFactor)
    {
        currentEnergy += energyPerSecond * reelFactor * Time.deltaTime;
        currentEnergy = Mathf.Clamp(currentEnergy, 0f, maxEnergy);
        UpdateUI();
    }

    public bool TryUseEnergy()
    {
        if (currentEnergy >= 1f)
        {
            currentEnergy -= 1f;
            UpdateUI();
            return true;
        }
        return false;
    }

    public void ResetEnergy()
    {
        currentEnergy = 0f;
        UpdateUI();
    }

    public int GetCurrentEnergyCount()
    {
        return Mathf.FloorToInt(currentEnergy);
    }

    private void UpdateUI()
    {
        if (energyFillImage != null)
        {
            energyFillImage.fillAmount = Mathf.Clamp01(currentEnergy / maxEnergy);
        }
    }
}
