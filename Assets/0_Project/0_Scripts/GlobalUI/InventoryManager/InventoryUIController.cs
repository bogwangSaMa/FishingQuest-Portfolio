using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class InventoryUIController : MonoBehaviour
{
    public static InventoryUIController Instance { get; private set; }

    [Header("UI 레퍼런스")]
    [Tooltip("인벤토리 전체 패널 GameObject")]
    [SerializeField] private GameObject panel;
    [Tooltip("아이템 슬롯이 배치될 Content 영역(그리드)")]
    [SerializeField] private Transform contentParent;
    [Tooltip("인벤토리용 SlotUI 프리팹")]
    [SerializeField] private GameObject slotPrefab;
    [Tooltip("사용 중 슬롯 / 최대 슬롯을 표시할 TMP 텍스트")]
    [SerializeField] private TMP_Text slotCounterText;

    [Header("장비 슬롯 레퍼런스")]
    [Tooltip("EquipmentType 순서대로 배치된 슬롯 컨테이너들")]
    [SerializeField] private Transform[] equipmentSlotContainers;
    [Tooltip("장비 슬롯에 올릴 SlotUI 프리팹 (인벤토리과 동일)")]
    [SerializeField] private GameObject slotUIPrefab;

    [Header("플레이어 정보")]
    [Tooltip("플레이어 레벨을 표시할 TMP 텍스트")]
    [SerializeField] private TMP_Text levelText;
    [Tooltip("플레이어 전투력(totalPower)을 표시할 TMP 텍스트")]
    [SerializeField] private TMP_Text powerText;

    private InventoryManager inventory => InventoryManager.Instance;
    private TabController tabs => TabController.Instance;
    private PlayerDataManager pdm => PlayerDataManager.Instance;

    void Awake()
    {

        if (Instance == null)
        {
            Instance = this;
            //DontDestroyOnLoad(gameObject);
            inventory.OnInventoryChanged += RefreshUI;
        }
        else
        {
            //Destroy(gameObject);
            return;
        }
    }

    void OnEnable()
    {
        RefreshUI();
    }

    void OnDisable()
    {
        // 1) 탭 리셋
        tabs?.ResetToEquipmentTab();

        // 2) 인벤토리 내용 갱신
        RefreshUI();

        // 3) 디테일 패널 즉시 닫기
        var stats = StatsDetailController.Instance;
        if (stats != null)
            stats.ResetDetailImmediate();
        if (inventory != null)
            inventory.OnInventoryChanged -= RefreshUI;
    }

/*    /// <summary>
    /// 인벤토리 패널 온/오프 토글
    /// </summary>
    public void TogglePanel()
    {
        Debug.Log("리프레시 됨3");
        if (panel == null) return;

        bool willOpen = !panel.activeSelf;
        panel.SetActive(willOpen);

        if (willOpen)
        {
            if (tabs != null)
                tabs.ResetToEquipmentTab();
            RefreshUI();
            
        }
    }*/

    /// <summary>
    /// 인벤토리 + 장비 슬롯을 모두 갱신
    /// </summary>
    public void RefreshUI()
    {
        var pc = PlayerController.Instance;
        var pd = pdm.playerData;

        /*        // (A) 1) 런타임 모디파이어 전량 초기화
                pc.ClearModifiers();

                // (B) 2) 현재 장착된 모든 EquipmentSlot에 대해 모디파이어 재적용
                foreach (EquipmentType type in Enum.GetValues(typeof(EquipmentType)))
                {
                    string guid = pd.equipped.GetSlotGuid(type);
                    if (string.IsNullOrEmpty(guid)) continue;

                    var slot = InventoryManager.Instance.GetSlotByGuid(guid);
                    if (slot != null && slot.currentStats != null)
                        pc.AddStatEntries(slot.currentStats);
                }

                // (C) 3) 최종 스탯 계산
                pc.RecalculateAllStats();*/
        pc.RefreshAllStats();

        // (D) 4) 레벨·전투력 표시
        if (levelText != null)
            levelText.text = $"{pd.level}";
        if (powerText != null)
            powerText.text = $"{Mathf.RoundToInt(pc.GetTotalPower())}";

        // (E) 5) 인벤토리/장착 패널 갱신
        RefreshEquipmentPanel();
        RefreshInventoryPanel();

        // (F) 상세 스탯 패널이 열려 있으면 즉시 갱신
        var statsCtrl = StatsDetailController.Instance;
        if (statsCtrl != null && statsCtrl.IsOpen)
            statsCtrl.RefreshDetailPublic();
    }


    /// <summary>
    /// 좌측에 배치된 장비 슬롯들을 갱신합니다.
    /// </summary>
    private void RefreshEquipmentPanel()
    {
        for (int i = 0; i < equipmentSlotContainers.Length; i++)
        {
            var container = equipmentSlotContainers[i];
            var type = (EquipmentType)i;

            // 이전 자식 모두 제거
            foreach (Transform child in container)
                Destroy(child.gameObject);

            // EquippedData에서 이 타입에 매핑된 slotGuid 읽어오기
            string slotGuid = pdm.playerData.equipped.GetSlotGuid(type);
            if (string.IsNullOrEmpty(slotGuid))
                continue;

            // GUID로 인벤토리 슬롯 객체 조회
            var invSlot = InventoryManager.Instance.GetSlotByGuid(slotGuid);
            if (invSlot == null)
                continue;

            // SlotUI 프리팹을 컨테이너 자식으로 인스턴스화하고 InventorySlot 기반 Setup 호출
            var go = Instantiate(slotUIPrefab, container);
            go.GetComponent<SlotUI>()?.Setup(invSlot);
        }
    }

    /// <summary>
    /// 우측 Content 영역에 인벤토리 슬롯을 갱신합니다.
    /// </summary>
    private void RefreshInventoryPanel()
    {
        // 슬롯 카운터 갱신
        var inv = pdm.playerData.inventory;
        int used = inv.equipmentSlots.Count
                  + inv.runeSlots.Count
                  + inv.consumableSlots.Count
                  + inv.othersSlots.Count;
        int total = inv.maxSlots;
        if (slotCounterText != null)
            slotCounterText.text = $"{used}/{total}";

        // 기존 슬롯 제거
        foreach (Transform child in contentParent)
            Destroy(child.gameObject);

        // 선택된 카테고리 콘텐츠 조회
        ItemCategory category = tabs != null ? tabs.currentCategory : ItemCategory.Equipment;
        List<InventorySlot> slots = inventory.GetSlotsByCategory(category);

        // Equipment 카테고리인 경우, 레어도 순으로 정렬
        if (category == ItemCategory.Equipment)
        {
            slots = slots
                .Where(slot => inventory.TryGetItemSO(slot.itemId, out var so) && so is EquipmentSO)
                .OrderByDescending(slot =>
                {
                    var so = inventory.GetItemSO(slot.itemId) as EquipmentSO;
                    return so != null ? so.rarity : Rarity.Common;
                })
                .ToList();
        }


        // 슬롯 생성
        foreach (var data in slots)
        {
            if (!inventory.TryGetItemSO(data.itemId, out var so))
                continue;

            var slotGO = Instantiate(slotPrefab, contentParent);
            slotGO.name = data.guid;
            slotGO.GetComponent<SlotUI>()?.Setup(data);
        }
    }
}
