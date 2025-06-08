using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System;

public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager Instance { get; private set; }
    public PlayerData playerData { get; private set; }
    public event Action OnStatsChanged;

    /// <summary>
    /// 플레이어가 잡은 물고기 목록이 변경되었음을 알립니다.
    /// </summary>
    public event Action OnCaughtFishesChanged;

    public Dictionary<string, PetSO> petTemplates { get; private set; }

    private string fileName = "player_data.json";
    private string filePath => Path.Combine(Application.persistentDataPath, fileName);

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Load();
            LoadPetTemplates();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void LoadPetTemplates()
    {
        petTemplates = new Dictionary<string, PetSO>();

        foreach (var pd in playerData.playerPets)
        {
            string id = pd.petId;
            if (petTemplates.ContainsKey(id))
                continue;

            var so = Resources.Load<PetSO>($"Pets/{id}");
            if (so != null)
            {
                petTemplates.Add(id, so);
            }
            else
            {
                Debug.LogWarning($"[PetDataManager] PetSO not found for id: {id}");
            }
        }
        Debug.Log($"[PetDataManager] Loaded {petTemplates.Count} PetSO from JSON.");
    }

    /// <summary>PlayerData.json이 있으면 불러오고, 없으면 기본 데이터 생성 후 저장</summary>
    public void Load()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            playerData = JsonUtility.FromJson<PlayerData>(json);
        }
        else
        {
            playerData = CreateDefaultData();
            Save();
        }
    }

    /// <summary>현재 playerData를 JSON으로 저장</summary>
    public void Save()
    {
        string json = JsonUtility.ToJson(playerData, true);
        File.WriteAllText(filePath, json);
    }

    /// <summary>
    /// 외부에서 통계 변경을 알릴 때 호출하세요.
    /// </summary>
    public void NotifyStatsChanged()
    {
        OnStatsChanged?.Invoke();
    }

    /// <summary>인벤토리 슬롯 GUID를 받아 그 슬롯을 해당 타입에 장착</summary>
    public void EquipSlot(string slotGuid)
    {
        var slot = InventoryManager.Instance.GetSlotByGuid(slotGuid);
        if (slot == null) return;

        InventoryManager.Instance.TryGetItemSO(slot.itemId, out var so);
        var eqType = ((EquipmentSO)so).equipmentType;

        // 1) GUID만 저장
        playerData.equipped.SetSlotGuid(eqType, slotGuid);

        // 2) 런타임 모디파이어로 장착 아이템 스탯 추가
        if (slot.currentStats != null && slot.currentStats.Count > 0)
            PlayerController.Instance.AddStatEntries(slot.currentStats);

        Save();

        // 3) UI 갱신 및 이벤트
        InventoryUIController.Instance.RefreshUI();
        OnStatsChanged?.Invoke();
    }

    public void UnequipSlot(EquipmentType slotType)
    {
        // 1) 언장착 전, 이전 GUID로 슬롯 조회
        string prevGuid = playerData.equipped.GetSlotGuid(slotType);
        var prevSlot = InventoryManager.Instance.GetSlotByGuid(prevGuid);

        // 2) GUID만 제거
        playerData.equipped.SetSlotGuid(slotType, "");

        // 3) 런타임 모디파이어에서 해당 아이템 스탯 제거
        if (prevSlot != null && prevSlot.currentStats != null && prevSlot.currentStats.Count > 0)
            PlayerController.Instance.RemoveStatEntries(prevSlot.currentStats);

        Save();

        // 4) UI 갱신 및 이벤트
        InventoryUIController.Instance.RefreshUI();
        OnStatsChanged?.Invoke();
    }

    public void SavePlayerData()
    {
        var json = JsonUtility.ToJson(playerData, true);
        File.WriteAllText(filePath, json);
    }

    /// <summary>
    /// 물고기 잡힘을 기록하고, JSON 저장 후 이벤트 발생
    /// </summary>
    public void RecordCaughtFish(PlayerFishData record)
    {
        playerData.caughtFishes.Add(record);
        SavePlayerData();
        OnCaughtFishesChanged?.Invoke();
    }



    private PlayerData CreateDefaultData()
    {
        var data = new PlayerData
        {
            playerId = "Player_001",
            nickname = "Tester",
            level = 30,
            exp = 0,
            baseStats = new PlayerBaseStats(),
            equipped = new EquippedData(),
            inventory = new InventoryData(),
            equippedPetIds = new List<string>(),
            playerPets = new List<PlayerPetData>()
        };

        // 1) 장비 카테고리 기본 슬롯
        EquipmentSO[] equipmentSOs = Resources.LoadAll<EquipmentSO>("Items/Equipments");
        foreach (var eq in equipmentSOs)
        {
            data.inventory.equipmentSlots.Add(new InventorySlot
            {
                itemId = eq.id,
                count = 1,
                guid = System.Guid.NewGuid().ToString(),     
                currentStats = new List<StatEntry>(eq.baseStats),                 
            });
        }

        // 2) 룬 카테고리 기본 슬롯
        data.inventory.runeSlots.AddRange(new[]
        {
        new InventorySlot { itemId = "Rune_1",  count = 1 },
        new InventorySlot { itemId = "Rune_2", count = 1 },
        new InventorySlot { itemId = "Rune_3",  count = 1 }
    });

        // 3) 소비템 카테고리 기본 슬롯
        data.inventory.consumableSlots.AddRange(new[]
        {
        new InventorySlot { itemId = "Consumable_1", count = 5 },
        new InventorySlot { itemId = "Consumable_2",   count = 3 },
        new InventorySlot { itemId = "Consumable_3", count = 2 }
    });

        // 4) 기타 카테고리 기본 슬롯
        data.inventory.othersSlots.AddRange(new[]
        {
        new InventorySlot { itemId = "Other_1",   count = 50 },
        new InventorySlot { itemId = "Other_2",  count = 50 },
        new InventorySlot { itemId = "Other_3", count = 50 },
        new InventorySlot { itemId = "Other_4", count = 50 },
        new InventorySlot { itemId = "Other_5", count = 50 }
    });
        // ② 테스트용: Resources/Resources/Pets 폴더의 모든 PetSO 로딩
        PetSO[] petSOs = Resources.LoadAll<PetSO>("Pets");
        foreach (var petSO in petSOs)
        {
            data.playerPets.Add(new PlayerPetData
            {
                petId = petSO.id,
                currentXp = 0,     // 기본 경험치
                starCount = 1    // 기본 1★ 로 설정
            });
        }

        return data;
    }
}
