using UnityEngine;
using System.Collections.Generic;
using TMPro;

/// <summary>
/// InventoryUIController는 InventoryPanel 자체에 붙여서,
/// 패널이 열릴 때 항상 장비 탭부터 초기화하고,
/// 선택된 탭의 카테고리 슬롯을 표시합니다.
/// 인벤토리 데이터 변경 시에도 UI를 갱신합니다.
/// </summary>
public class InventoryUIController : MonoBehaviour
{
    public static InventoryUIController Instance { get; private set; }

    [Header("UI 레퍼런스")]
    [Tooltip("인벤토리 전체 패널 GameObject")][SerializeField] private GameObject panel;
    [Tooltip("아이템 슬롯이 배치될 Content 영역(그리드)")][SerializeField] private Transform contentParent;
    [Tooltip("아이템 슬롯 Prefab")][SerializeField] private GameObject slotPrefab;

    [Header("슬롯 카운터 텍스트")]
    [Tooltip("사용 중 슬롯 / 최대 슬롯을 표시할 TMP 텍스트")]
    [SerializeField] private TMP_Text slotCounterText;

    private InventoryManager inventory => InventoryManager.Instance;
    private TabController tabs => TabController.Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            // 인벤토리 데이터 변경 시 UI 자동 갱신
            inventory.OnInventoryChanged += RefreshUI;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void OnEnable()
    {
        RefreshUI();
    }


    void OnDisable()
    {
        // 구독 해제
        if (inventory != null)
            inventory.OnInventoryChanged -= RefreshUI;
    }

    /// <summary>
    /// 인벤토리 패널 온/오프 토글
    /// </summary>
    public void TogglePanel()
    {
        if (panel == null) return;

        bool willOpen = !panel.activeSelf;
        panel.SetActive(willOpen);

        if (willOpen)
        {
            // 패널 활성 시 장비 탭(인덱스 0) 초기화 및 UI 갱신
            if (tabs != null)
                tabs.ResetToEquipmentTab();
            RefreshUI();
        }
    }

    /// <summary>
    /// 선택된 탭의 카테고리 슬롯을 Content에 생성
    /// </summary>
    public void RefreshUI()
    {
        // 0) 슬롯 카운터 갱신
        var inv = PlayerDataManager.Instance.playerData.inventory;
        int used = inv.equipmentSlots.Count
                  + inv.runeSlots.Count
                  + inv.consumableSlots.Count
                  + inv.othersSlots.Count;
        int total = inv.maxSlots;
        if (slotCounterText != null)
            slotCounterText.text = $"{used}/{total}";

        //if (contentParent == null || slotPrefab == null) return;

        // 기존 슬롯 제거
        foreach (Transform child in contentParent)
            Destroy(child.gameObject);

        // 현재 선택된 카테고리 가져오기
        ItemCategory category = tabs != null ? tabs.currentCategory : ItemCategory.Equipment;

        // 해당 카테고리 슬롯 데이터 조회
        List<InventorySlot> slots = inventory.GetSlotsByCategory(category);

        // 슬롯 생성
        foreach (InventorySlot data in slots)
        {
            if (!inventory.TryGetItemSO(data.itemId, out var so))
                continue;

            GameObject slotGO = Instantiate(slotPrefab, contentParent);
            slotGO.name = so.id;

            var slotUI = slotGO.GetComponent<SlotUI>();
            if (slotUI != null)
                slotUI.Setup(so, data.count);
        }
    }
}
