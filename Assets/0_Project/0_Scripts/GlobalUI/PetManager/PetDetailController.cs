using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
using System.Collections.Generic;

public class PetDetailController : MonoBehaviour
{
    public static PetDetailController Instance { get; private set; }

    [Header("패널")] public GameObject panel;
    [Header("오버레이")] public GameObject overlay;

    [Header("버튼")] public Button backButton;
    public Button add100Button, add1000Button, add10000Button, add100000Button, add1000000Button;
    public Button resetXpButton, promoteButton;

    [Header("Header")]
    public Image petIcon;
    public TMP_Text nameText;
    public Image[] starImages;
    public TMP_Text levelText, expText;

    [Header("본문")]
    public TMP_Text descriptionText;

    [Header("스탯 컨테이너")]
    public RectTransform statContainer;
    public GameObject statEntryPrefab;  // 프리팹: 이름·값 TMP 두 개

    [Header("스킬")]
    public GameObject[] skillPanels;    // 0=Active, 1~3=Passive
    public Image[] skillIcons;
    [Header("패시브 락 오버레이")]
    public Image[] lockOverlayImages;
    public TMP_Text[] lockOverlayTexts;

    private PlayerPetData currentPetData;
    private PetSO currentPetSO;
    private PetTier currentTier;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            panel.SetActive(false); overlay.SetActive(false);
            backButton.onClick.AddListener(HideDetail);
            overlay.GetComponent<Button>()?.onClick.AddListener(HideDetail);
            add100Button.onClick.AddListener(() => OnAddXp(100));
            add1000Button.onClick.AddListener(() => OnAddXp(1000));
            add10000Button.onClick.AddListener(() => OnAddXp(10000));
            add100000Button.onClick.AddListener(() => OnAddXp(100000));
            add1000000Button.onClick.AddListener(() => OnAddXp(1000000));
            resetXpButton.onClick.AddListener(OnResetXp);
            promoteButton.onClick.AddListener(OnPromote);
        }
        else Destroy(gameObject);
    }

    public void ShowDetail(string petId)
    {
        var pdList = PlayerDataManager.Instance.playerData.playerPets;
        currentPetData = pdList.First(x => x.petId == petId);
        currentPetSO = PlayerDataManager.Instance.petTemplates[petId];
        currentTier = currentPetSO.tiers.First(t => t.starCount == currentPetData.starCount);
        RefreshUI(); panel.SetActive(true); overlay.SetActive(true);
    }

    private void RefreshUI()
    {
        petIcon.sprite = currentTier.tierIcon ?? currentPetSO.icon;
        nameText.text = string.IsNullOrEmpty(currentTier.tierName) ? currentPetSO.petName : currentTier.tierName;
        for (int i = 0; i < starImages.Length; i++) starImages[i].gameObject.SetActive(i < currentPetData.starCount);

        int lvl = currentPetData.Level;
        levelText.text = $"Lv.{lvl}";
        int xpStart = LevelSystem.GetTotalXpForLevel(lvl);
        int xpNext = LevelSystem.GetXpForNextLevel(lvl);
        int xpInto = Mathf.Clamp(currentPetData.currentXp - xpStart, 0, xpNext);
        expText.text = $"{xpInto} / {xpNext} XP";

        descriptionText.text = string.IsNullOrEmpty(currentTier.tierDescription)
            ? currentPetSO.description
            : currentTier.tierDescription;

        RefreshStats();
        RefreshSkills();
    }

    public void HideDetail()
    {
        panel.SetActive(false); overlay.SetActive(false);
        PetManagerUI.Instance.RefreshList();
        EquippedPetsPanelController.Instance.RefreshSlots();
    }

    private void RefreshStats()
    {
        // 기존 항목 제거
        foreach (Transform child in statContainer) Destroy(child.gameObject);

        // 새로운 보너스 딕셔너리 가져오기
        var bonuses = PetStatCalculator.CalculatePetBonus(currentPetSO, currentPetData);
        // 원하는 순서로 표시
        StatType[] order = { StatType.ATK, StatType.DMG, StatType.STR, StatType.CRIT,
                             StatType.CRIT_DMG, StatType.PEN, StatType.CTRL,
                             StatType.RARE_C, StatType.BIG_C };

        foreach (var type in order)
        {
            if (!bonuses.TryGetValue(type, out var val)) continue;
            string disp = "";
            if (Mathf.Abs(val.flat) > 0.0001f)
                disp += $"+{val.flat:F0} ";
            if (Mathf.Abs(val.percent) > 0.0001f)
                disp += $"+{val.percent:F0}%";
            if (string.IsNullOrWhiteSpace(disp)) continue;

            var go = Instantiate(statEntryPrefab, statContainer);
            var texts = go.GetComponentsInChildren<TMP_Text>();
            texts[0].text = type.ToString();
            texts[1].text = disp.Trim();
        }
    }

    private void RefreshSkills()
    {
        // 액티브 슬롯
        if (currentPetSO.activeSkill != null)
        {
            skillPanels[0].SetActive(true);
            skillIcons[0].sprite = currentPetSO.activeSkill.icon;
            skillIcons[0].preserveAspect = true;
        }
        else skillPanels[0].SetActive(false);

        int star = currentPetData.starCount;
        for (int i = 0; i < lockOverlayImages.Length; i++)
        {
            int requirement = i + 3;
            bool unlocked = star >= requirement;
            lockOverlayImages[i].gameObject.SetActive(!unlocked);
            lockOverlayTexts[i].gameObject.SetActive(!unlocked);
            if (unlocked && i < currentPetSO.passiveSkills.Count)
            {
                skillIcons[i + 1].sprite = currentPetSO.passiveSkills[i].icon;
                skillIcons[i + 1].preserveAspect = true;
            }
            else lockOverlayTexts[i].text = $"Unlock at {requirement}★";
        }
    }

    private void OnAddXp(int amount)
    {
        currentPetData.AddXp(amount);
        PlayerDataManager.Instance.SavePlayerData();
        RefreshUI();

        if (PlayerDataManager.Instance.playerData.equippedPetIds.Contains(currentPetData.petId))
            PlayerController.Instance.RefreshAllStats();
    }

    private void OnResetXp()
    {
        currentPetData.currentXp = 0;
        currentPetData.starCount = 1;
        PlayerDataManager.Instance.SavePlayerData();
        currentTier = currentPetSO.tiers.First(t => t.starCount == 1);
        RefreshUI();
    }

    private void OnPromote()
    {
        if (currentPetData.Level >= currentTier.maxLevel)
        {
            currentPetData.starCount = Mathf.Min(currentPetData.starCount + 1, currentPetSO.tiers.Count);
            PlayerDataManager.Instance.SavePlayerData();
            currentTier = currentPetSO.tiers.First(t => t.starCount == currentPetData.starCount);
            RefreshUI();

            if (PlayerDataManager.Instance.playerData.equippedPetIds.Contains(currentPetData.petId))
                PlayerController.Instance.RefreshAllStats();
        }
        else Debug.LogWarning("Level must reach max before promotion.");
    }
}
