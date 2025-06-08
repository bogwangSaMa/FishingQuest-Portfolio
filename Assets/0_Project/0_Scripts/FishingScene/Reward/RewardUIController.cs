using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Linq;
using System.Collections.Generic;

public class RewardUIController : MonoBehaviour
{
    [Header("패널")]
    [SerializeField] private GameObject rewardPanel;

    [Header("물고기 정보")]
    [SerializeField] private Image fishImage;
    [SerializeField] private TMP_Text rewardText;
    [SerializeField] private TMP_Text lengthText;

    [Header("레어도 별")]
    [SerializeField] private Image[] starImages;

    [Header("보상 아이템 슬롯")]
    [SerializeField] private GameObject materialSlotPrefab;
    [SerializeField] private Transform rewardContainer;

    [Header("보너스 스탯 표시")]
    [SerializeField] private TMP_Text bonusStatsText;

    [Header("다음 버튼")]
    [SerializeField] private Button nextButton;

    private void Awake()
    {
        if (nextButton != null)
            nextButton.onClick.AddListener(OnClickConfirm);
    }

    /// <summary>
    /// FishingCycleManager.OnFishDefeated에서 호출
    /// </summary>
    public void ShowReward(FishEntity fishEntity)
    {
        rewardPanel.SetActive(true);

        //  물고기 기본 정보
        fishImage.sprite = fishEntity.Sprite;
        rewardText.text = fishEntity.FishName;
        lengthText.text = $"{fishEntity.Size:F1} cm";
        int stars = (int)fishEntity.Rarity + 1;
        for (int i = 0; i < starImages.Length; i++)
            starImages[i].gameObject.SetActive(i < stars);

        //  보상 아이템 슬롯
        foreach (Transform c in rewardContainer)
            Destroy(c.gameObject);
        foreach (var (item, cnt) in fishEntity.Drops)
        {
            var go = Instantiate(materialSlotPrefab, rewardContainer);
            var slot = go.GetComponent<MaterialSlotUI>();
            slot.Setup(item.icon, cnt, cnt);
        }

        //  보너스 스탯 텍스트
        bonusStatsText.text = string.Join("\n",
            fishEntity.BonusStats.Select(s =>
            {
                string flat = s.value.flat != 0 ? $"{s.value.flat:F0}" : "";
                string pct = s.value.percent != 0 ? $" ( {s.value.percent:F0}%)" : "";
                return $"{s.type}: {flat}{pct}";
            })
        );
    }

    public void OnClickConfirm()
    {
        rewardPanel.SetActive(false);
        FishingCycleManager.Instance.ResetCycle();
        FishingEventManager.RaiseFishingCycleEnded();
    }
}
