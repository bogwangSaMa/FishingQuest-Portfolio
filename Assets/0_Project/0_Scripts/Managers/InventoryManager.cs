using System;
using System.Collections.Generic;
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
        var allItems = Resources.LoadAll<ItemSO>("Items");
        foreach (var so in allItems)
        {
            if (!_itemDatabase.ContainsKey(so.id))
                _itemDatabase.Add(so.id, so);
            else
                Debug.LogWarning($"중복된 ItemSO id 발견: {so.id}");
        }
        Debug.Log($"ItemDatabase 로드 완료: {_itemDatabase.Count}개 아이템 등록");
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
        var all = new List<InventorySlot>();
        all.AddRange(inv.equipmentSlots);
        all.AddRange(inv.runeSlots);
        all.AddRange(inv.consumableSlots);
        all.AddRange(inv.othersSlots);
        return all;
    }

    /// <summary>
    /// 아이템 추가: SO에서 카테고리 읽어서 해당 리스트에 넣음
    /// </summary>
/*    public bool AddItem(string itemId, int qty)
    {
        if (!_itemDatabase.TryGetValue(itemId, out var so))
        {
            Debug.LogWarning($"AddItem 실패: '{itemId}' 아이템 없음");
            return false;
        }

        var list = GetList(so.category);
        var slot = list.Find(s => s.itemId == itemId);
        if (slot != null)
        {
            slot.count = Mathf.Min(slot.count + qty, so.maxStack);
        }
        else
        {
            list.Add(new InventorySlot
            {
                itemId = itemId,
                count = Mathf.Min(qty, so.maxStack)
            });
        }

        OnInventoryChanged?.Invoke();
        PlayerDataManager.Instance.Save();
        return true;
    }*/

    public bool AddItem(string itemId, int qty)
    {
        if (!_itemDatabase.TryGetValue(itemId, out var so))
        {
            Debug.LogWarning($"AddItem 실패: '{itemId}' 아이템 없음");
            return false;
        }

        var inv = PlayerDataManager.Instance.playerData.inventory;

        // 1) 네 개 리스트 합쳐서 사용 중인 슬롯 수 계산
        int usedSlots = inv.equipmentSlots.Count
                      + inv.runeSlots.Count
                      + inv.consumableSlots.Count
                      + inv.othersSlots.Count;

        // 2) 같은 슬롯이 이미 있으면 새 슬롯 필요 없음
        var list = GetList(so.category);
        bool hasSlot = list.Exists(s => s.itemId == itemId);
        bool needsSlot = !hasSlot;

        // 3) 빈 슬롯이 필요한데 이미 가득 찼으면 추가 차단
        if (needsSlot && usedSlots >= inv.maxSlots)
        {
            Debug.LogWarning("인벤토리가 가득 찼습니다. 슬롯을 확장하세요.");
            return false;
        }

        // 4) 기존 로직: 중첩 가능 → count 증가, 아니면 새 슬롯 추가
        if (hasSlot)
        {
            var slot = list.Find(s => s.itemId == itemId);
            slot.count = Mathf.Min(slot.count + qty, so.maxStack);
        }
        else
        {
            list.Add(new InventorySlot
            {
                itemId = itemId,
                count = Mathf.Min(qty, so.maxStack)
            });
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
}
