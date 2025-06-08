using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }
    public event Action OnInventoryChanged;

    private Dictionary<string, ItemSO> _itemDatabase;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadItemDatabase();
        }
        else Destroy(gameObject);
    }

    // Resources/Items 폴더(및 하위) 안의 모든 ItemSO 로드
    private void LoadItemDatabase()
    {
        _itemDatabase = new Dictionary<string, ItemSO>();
        foreach (var so in Resources.LoadAll<ItemSO>("Items"))
            _itemDatabase[so.id] = so;
    }


    // 카테고리별 슬롯 리스트를 반환하는 헬퍼
    private List<InventorySlot> GetList(ItemCategory cat)
    {
        var inv = PlayerDataManager.Instance.playerData.inventory;
        return cat switch
        {
            ItemCategory.Equipment => inv.equipmentSlots,
            ItemCategory.Rune => inv.runeSlots,
            ItemCategory.Consumable => inv.consumableSlots,
            ItemCategory.Others => inv.othersSlots,
            _ => inv.othersSlots
        };
    }

    /// <summary>
    /// 특정 카테고리에 속한 슬롯만 반환
    /// </summary>
    public List<InventorySlot> GetSlotsByCategory(ItemCategory cat)
        => GetList(cat);

    /// <summary>
    /// 전체 슬롯(4개 리스트 합친 것)을 한 번에 보고 싶을 때
    /// </summary>
    public List<InventorySlot> GetAllSlots()
    {
        var inv = PlayerDataManager.Instance.playerData.inventory;
        return inv.equipmentSlots
            .Concat(inv.runeSlots)
            .Concat(inv.consumableSlots)
            .Concat(inv.othersSlots)
            .ToList();
    }

    /// <summary>GUID로 슬롯 객체를 찾아옵니다.</summary>
    public InventorySlot GetSlotByGuid(string guid)
        => GetAllSlots().FirstOrDefault(s => s.guid == guid);

    public bool AddItem(string itemId, int qty)
    {
        // 1) SO 읽어오기
        if (!_itemDatabase.TryGetValue(itemId, out var so))
        {
            Debug.LogWarning($"AddItem 실패: '{itemId}' 아이템 없음");
            return false;
        }

        var inv = PlayerDataManager.Instance.playerData.inventory;
        var list = GetList(so.category);

        // 2) 스택 가능 여부 판단
        bool isStackable = so.maxStack > 1;
        InventorySlot slot = isStackable
            ? list.Find(s => s.itemId == itemId)
            : null;

        // 3) 슬롯 여유 체크
        int usedSlots = GetAllSlots().Count;
        bool canAdd = (slot != null) || (usedSlots < inv.maxSlots);
        if (!canAdd)
        {
            Debug.LogWarning("인벤토리가 가득 찼습니다.");
            return false;
        }

        // 4) 스택 처리
        if (slot != null)
        {
            // 스택 가능한 아이템만 이 브랜치로 옴
            slot.count = Mathf.Min(slot.count + qty, so.maxStack);
        }
        else
        {
            // 비스택 아이템 또는 신규 스택 슬롯 생성
            // qty가 1보다 클 경우를 대비해 반복 처리
            for (int i = 0; i < qty; i++)
            {
                if (GetAllSlots().Count >= inv.maxSlots)
                    break;

                var newSlot = new InventorySlot
                {
                    itemId = itemId,
                    count = isStackable
                                     ? Mathf.Min(qty, so.maxStack)
                                     : 1,
                    guid = Guid.NewGuid().ToString(),
                    currentStats = so is EquipmentSO eq
                                     ? new List<StatEntry>(eq.baseStats)
                                     : new List<StatEntry>(),
                };
                list.Add(newSlot);
            }
        }

        // 5) 변경 알림 및 저장
        OnInventoryChanged?.Invoke();
        PlayerDataManager.Instance.Save();
        return true;
    }

    /// <summary>
    /// 아이템 제거: SO에서 카테고리 읽어서 해당 리스트에서 제거
    /// </summary>
    public bool RemoveItem(string itemId, int qty)
    {
        if (!_itemDatabase.TryGetValue(itemId, out var so))
        {
            Debug.LogWarning($"RemoveItem 실패: '{itemId}' 아이템 없음");
            return false;
        }

        var list = GetList(so.category);
        var slot = list.Find(s => s.itemId == itemId);
        if (slot == null)
        {
            Debug.LogWarning($"RemoveItem 실패: '{itemId}' 슬롯 없음");
            return false;
        }

        slot.count -= qty;
        if (slot.count <= 0) list.Remove(slot);

        OnInventoryChanged?.Invoke();
        PlayerDataManager.Instance.Save();
        return true;
    }

    /// <summary>
    /// id로 ItemSO를 꺼내는 헬퍼
    /// </summary>
    public bool TryGetItemSO(string itemId, out ItemSO so)
        => _itemDatabase.TryGetValue(itemId, out so);


    /// <summary>
    /// id로 ItemSO를 반환하는 헬퍼 (null 반환 가능)
    /// </summary>
    public ItemSO GetItemSO(string itemId)
    {
        _itemDatabase.TryGetValue(itemId, out var so);
        return so;
    }

    /// <summary>
    /// 지정한 아이템 ID의 현재 보유 수량을 반환합니다.
    /// </summary>
    public int GetItemCount(string itemId)
    {
        return GetAllSlots()
            .Where(s => s.itemId == itemId)
            .Sum(s => s.count);
    }
}
