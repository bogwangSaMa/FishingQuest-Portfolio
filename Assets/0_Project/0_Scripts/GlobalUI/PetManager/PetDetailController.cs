using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
using System.Collections.Generic;

public class PetDetailController : MonoBehaviour
{
    public static PetDetailController Instance { get; private set; }

    [Header("패널")]
    public GameObject panel;          // DetailPanel 루트 (inactive 상태)
    public GameObject overlay;        // 불투명 검은 배경 패널

    [Header("버튼")]
    public Button backButton;         // 닫기 버튼

    [Header("Header")]
    public Image petIcon;
    public TMP_Text nameText;
    public Image[] starImages;
    public TMP_Text levelText;
    public TMP_Text expText;

    [Header("본문")]
    public TMP_Text descriptionText;

    [Header("스탯")]
    public RectTransform statContainer;    // VerticalLayoutGroup
    public GameObject statEntryPrefab;     // StatEntryUI(prefab)

    [Header("스킬")]                             // 새로 추가
    public GameObject[] skillPanels;          // 4개의 스킬 패널 (액티브1, 패시브3)
    public Image[] skillIcons;                // 각 패널에 표시할 아이콘

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            panel.SetActive(false);
            overlay.SetActive(false);
            backButton.onClick.AddListener(HideDetail);

            var ovBtn = overlay.GetComponent<Button>();
            if (ovBtn != null)
                ovBtn.onClick.AddListener(HideDetail);
        }
        else Destroy(gameObject);
    }

    /// <summary>
    /// petId 기준으로 상세 내용 채워서 열기
    /// </summary>
    public void ShowDetail(string petId)
    {
        // 1) 데이터 가져오기
        var pd = PlayerDataManager.Instance
                    .playerData.playerPets
                    .First(x => x.petId == petId);
        var so = PlayerDataManager.Instance.petTemplates[petId];
        var tier = so.tiers.First(t => t.starCount == pd.starCount);

        // 2) Header 세팅
        petIcon.sprite = tier.tierIcon != null ? tier.tierIcon : so.icon;
        nameText.text = !string.IsNullOrEmpty(tier.tierName)
                             ? tier.tierName
                             : so.petName;
        for (int i = 0; i < starImages.Length; i++)
            starImages[i].gameObject.SetActive(i < pd.starCount);

        levelText.text = $"Lv.{pd.level}";
        expText.text = $"{pd.currentExp}/{GetNextLevelExp(pd.level)}";

        // 3) 설명
        descriptionText.text = !string.IsNullOrEmpty(tier.tierDescription)
                                  ? tier.tierDescription
                                  : so.description;

        // 4) 스탯 리스트 갱신
        RefreshStats(so, pd, tier);

        // 5) 스킬 리스트 갱신
        RefreshSkills(so, pd);

        // 6) 패널 활성화
        overlay.SetActive(true);
        panel.SetActive(true);
    }

    public void HideDetail()
    {
        panel.SetActive(false);
        overlay.SetActive(false);
    }

    private void RefreshStats(PetSO so, PlayerPetData pd, PetTier tier)
    {
        foreach (Transform t in statContainer)
            Destroy(t.gameObject);

        var stats = so.baseStats;
        var entries = new (string name, string value)[]
        {
            ("ATK",      stats.ATK.ToString()),
            ("DMG",      stats.DMG.ToString("F2")),
            ("STR",      stats.STR.ToString()),
            ("CRIT",     stats.CRIT.ToString("P0")),
            ("CRIT_DMG", stats.CRIT_DMG.ToString("P0")),
            ("PEN",      stats.PEN.ToString("P0")),
            ("CTRL",     stats.CTRL.ToString()),
            ("RARE_C",   stats.RARE_C.ToString("P0")),
            ("BIG_C",    stats.BIG_C.ToString("P0"))
        };

        foreach (var e in entries)
        {
            var go = Instantiate(statEntryPrefab, statContainer);
            var ui = go.GetComponent<StatEntryUI>();
            ui.Setup(e.name, e.value);
        }
    }

    private void RefreshSkills(PetSO so, PlayerPetData pd)
    {
        // 모든 패널 숨기기
        for (int i = 0; i < skillPanels.Length; i++)
            skillPanels[i].SetActive(false);

        // 1) 액티브 스킬
        var skillList = new List<SkillSO>();
        if (so.activeSkill != null)
            skillList.Add(so.activeSkill);

        // 2) 패시브 스킬
        if (so.passiveSkills != null)
            skillList.AddRange(so.passiveSkills);

        // 3) 최대 4개까지 표시
        for (int i = 0; i < skillList.Count && i < skillPanels.Length; i++)
        {
            skillPanels[i].SetActive(true);
            // 아이콘 세팅
            var icon = skillIcons[i];
            icon.sprite = skillList[i].icon;
            icon.preserveAspect = true;
        }
    }

    private int GetNextLevelExp(int level)
    {
        return level * 100;
    }
}
