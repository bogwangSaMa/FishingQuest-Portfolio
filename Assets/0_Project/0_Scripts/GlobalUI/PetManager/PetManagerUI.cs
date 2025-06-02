// PetManagerUI.cs
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PetManagerUI : MonoBehaviour, IDropHandler
{
    [Header("탭 버튼들")]
    public List<PetTabButtonUI> tabButtons;

    [Header("펫 슬롯 컨테이너")]
    public RectTransform content;      // 드롭 영역이 될 ScrollView Content
    public GameObject petSlotPrefab;

    private FilterCategory _currentFilter = FilterCategory.All;
    public static PetManagerUI Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start() => SelectTab(FilterCategory.All);
    void OnEnable() => SelectTab(FilterCategory.All);

    public void SelectTab(FilterCategory filter)
    {
        _currentFilter = filter;
        foreach (var tb in tabButtons)
            tb.SetSelected(tb.category == filter);
        RefreshList();
    }

    public void RefreshList()
    {
        foreach (Transform t in content) Destroy(t.gameObject);
        var list = PetService.Instance.GetFilteredSortedPets(_currentFilter);
        foreach (var pd in list)
        {
            if (!PlayerDataManager.Instance.petTemplates.TryGetValue(pd.petId, out var so))
                continue;

            var slot = Instantiate(petSlotPrefab, content);
            var ui = slot.GetComponent<PetSlotUI>();
            ui.Setup(pd.petId, so.icon, pd.Level, pd.starCount);
            slot.GetComponent<Button>().onClick
                .AddListener(() => ShowDetail(pd.petId));
        }
    }

    private void ShowDetail(string petId)
    {
        PetDetailController.Instance.ShowDetail(petId);
    }

    // ───────────────────────────────────────────────────────────────────
    // IDropHandler 구현: 이 컨테이너 어디에든 드롭하면 '장착 해제'
    // ───────────────────────────────────────────────────────────────────
    public void OnDrop(PointerEventData eventData)
    {
        // 드래그 중이던 고스트 먼저 제거
        var dragged = eventData.pointerDrag?.GetComponent<PetSlotUI>();
        if (dragged == null) return;
        dragged.CancelDrag();

        // 장착 리스트에서 지우기
        var pm = PlayerDataManager.Instance;
        var equipped = pm.playerData.equippedPetIds;
        // Remove가 true면 실제 지워진 것
        if (equipped.Remove(dragged.PetId))
        {
            // 저장 & UI 갱신
            pm.playerData.equippedPetIds = equipped;
            pm.SavePlayerData();
            EquippedPetsPanelController.Instance.RefreshSlots();
            RefreshList();

            PlayerDataManager.Instance.NotifyStatsChanged();
        }

        
    }
}