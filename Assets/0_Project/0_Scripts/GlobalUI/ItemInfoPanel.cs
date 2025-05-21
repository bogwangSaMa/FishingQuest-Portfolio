using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemInfoPanel : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text countText;
    [SerializeField] private Button closeButton;

    // 새로 추가: 장착 버튼
    [SerializeField] private Button equipButton;
    [SerializeField] private TMP_Text equipButtonText;

    [SerializeField] private Transform statsParent;      // StatLine Prefab이 붙을 부모
    [SerializeField] private GameObject statLinePrefab;  // 위에서 만든 StatLine Prefab

    private EquipmentSO currentEquipment;
    private int currentCount;
    private InventorySlot currentSlot;

    void Awake()
    {
        // X 버튼 누르면 툴팁 닫기
        if (closeButton != null)
            closeButton.onClick.AddListener(() => InventoryTooltip.Instance.Hide());

        // Equip 버튼 클릭 리스너 등록
        if (equipButton != null)
            equipButton.onClick.AddListener(OnEquipClicked);
    }

    /// <summary>
    /// 인벤토리 슬롯 단위로 패널을 초기화합니다.
    /// </summary>
    public void Setup(InventorySlot slot)
    {
        currentSlot = slot;
        if (!InventoryManager.Instance.TryGetItemSO(slot.itemId, out var so))
            return;

        // 공통 UI
        iconImage.sprite = so.icon;
        nameText.text = so.displayName;
        countText.text = so.maxStack > 1 ? slot.count.ToString() : "";

        // 스탯 라인 초기화
        foreach (Transform t in statsParent) Destroy(t.gameObject);

        // **SO.category** 로 장비 여부 판단
        if (so.category != ItemCategory.Equipment)
        {
            equipButton.gameObject.SetActive(false);
        }
        else
        {
            // EquipmentSO로 캐스트해서 equipmentType 획득
            var eqType = ((EquipmentSO)so).equipmentType;
            var equippedGuid = PlayerDataManager.Instance.playerData
                                   .equipped.GetSlotGuid(eqType);
            bool isEquipped = equippedGuid == slot.guid;

            equipButton.onClick.RemoveAllListeners();
            equipButton.gameObject.SetActive(true);
            if (isEquipped)
            {
                equipButtonText.text = "Unequip";
                equipButton.onClick.AddListener(() =>
                {
                    PlayerDataManager.Instance.UnequipSlot(eqType);
                    InventoryTooltip.Instance.Hide();
                });
            }
            else
            {
                equipButtonText.text = "Equip";
                equipButton.onClick.AddListener(() =>
                {
                    PlayerDataManager.Instance.EquipSlot(slot.guid);
                    InventoryTooltip.Instance.Hide();
                });
            }

            // 스탯 라인 생성
            foreach (var entry in slot.currentStats)
            {
                if (entry.value.flat == 0f && entry.value.percent == 0f)
                    continue;
                var go = Instantiate(statLinePrefab, statsParent);
                go.GetComponent<StatLineUI>().Setup(entry);
            }
        }
    }


    private void OnEquipClicked()
    {
        if (currentSlot == null) 
            return;

        PlayerDataManager.Instance.EquipSlot(currentSlot.guid);
        InventoryTooltip.Instance.Hide();
    }
}
