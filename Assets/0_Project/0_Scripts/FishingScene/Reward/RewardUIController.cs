using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class RewardUIController : MonoBehaviour
{
    [SerializeField] private GameObject rewardPanel;
    [SerializeField] private TextMeshProUGUI rewardText;
    [SerializeField] private Image fishImage; // 나중에 sprite 표시할 때 사용

    public void ShowReward(FishSO fish)
    {
        rewardPanel.SetActive(true);
        rewardText.text = $"{fish.fishName}";

        // fish.Sprite가 있다면 여기서 적용 (지금은 생략 가능)
        // fishImage.sprite = fish.Sprite;
    }

    public void OnClickConfirm()
    {
        rewardPanel.SetActive(false);
        FishingCycleManager.Instance.ResetCycle(); // 상태 Idle로 전환
    }
}
