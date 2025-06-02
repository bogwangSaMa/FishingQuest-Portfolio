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
        if (!_itemDatabase.TryGetValue(itemId, out var so))
        {
            Debug.LogWarning($"AddItem 실패: '{itemId}' 아이템 없음");
            return false;
        }

        var inv = PlayerDataManager.Instance.playerData.inventory;
        var list = GetList(so.category);
        bool exists = list.Exists(s => s.itemId == itemId);
        int used = GetAllSlots().Count;
        bool canAdd = exists || used < inv.maxSlots;
        if (!canAdd)
        {
            Debug.LogWarning("인벤토리가 가득 찼습니다.");
            return false;
        }

        if (exists)
        {
            var slot = list.Find(s => s.itemId == itemId);
            slot.count = Mathf.Min(slot.count + qty, so.maxStack);
        }
        else
        {
            // 새 슬롯 생성 시 GUID·currentStats·equipmentType 세팅
            var newSlot = new InventorySlot
            {
                itemId = itemId,
                count = Mathf.Min(qty, so.maxStack),
                guid = Guid.NewGuid().ToString(),
                currentStats = so is EquipmentSO eq ? new List<StatEntry>(eq.baseStats) : new List<StatEntry>(),
            };
            list.Add(newSlot);
        }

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
}
