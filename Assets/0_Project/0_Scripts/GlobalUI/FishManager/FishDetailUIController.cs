// FishDetailUIController.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class FishDetailUIController : MonoBehaviour
{
    [Header("루트 패널")]
    [SerializeField] private GameObject detailPanel;

    [Header("뒤에 깔릴 DimPanel 버튼")]
    [SerializeField] private Button dimPanelButton;

    [Header("물고기 기본 정보")]
    [SerializeField] private Image fishImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private Image[] starImages;
    [SerializeField] private TMP_Text lengthText;

    [Header("스탯 정보")]
    [SerializeField] private TMP_Text statsText;

    [Header("버튼")]
    [SerializeField] private Button backButton;

    private void Awake()
    {
        // 상세창 숨기기
        detailPanel.SetActive(false);
        // 백버튼·DimPanel 클릭 시 모두 닫기
        backButton.onClick.AddListener(() => detailPanel.SetActive(false));
        dimPanelButton.onClick.AddListener(() => detailPanel.SetActive(false));
    }

    public void ShowDetail(PlayerFishData fishData)
    {
        var so = FishManager.Instance.GetFishSOById(fishData.fishId);

        // 기본 정보
        fishImage.sprite = so.sprite;
        nameText.text = fishData.fishName;

        // 레어도별 별 표시
        int starCount = (int)so.rarity + 1;
        for (int i = 0; i < starImages.Length; i++)
            starImages[i].gameObject.SetActive(i < starCount);

        // 길이
        lengthText.text = $"{fishData.length:F1} cm";

        // 보너스 스탯
        statsText.text = fishData.bonusStats.Count > 0
            ? string.Join("\n", fishData.bonusStats.Select(s =>
            {
                var flat = s.value.flat != 0 ? $"{s.value.flat:F0}" : "";
                var pct = s.value.percent != 0 ? $" ({s.value.percent:F0}%)" : "";
                return $"{s.type}: {flat}{pct}";
            }))
            : "보너스 스탯 없음";

        detailPanel.SetActive(true);
    }
}
