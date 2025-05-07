using UnityEngine;
using System.IO;
using System.Collections.Generic;

public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager Instance { get; private set; }
    public PlayerData playerData { get; private set; }

    private string fileName = "player_data.json";
    private string filePath => Path.Combine(Application.persistentDataPath, fileName);

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Load();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>PlayerData.json이 있으면 불러오고, 없으면 기본 데이터 생성 후 저장</summary>
    public void Load()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            playerData = JsonUtility.FromJson<PlayerData>(json);
            Debug.Log($"[Load] PlayerData loaded. Nickname: {playerData.nickname}");
        }
        else
        {
            playerData = CreateDefaultData();
            Save();
            Debug.Log($"[Load] No file found. Created new PlayerData at {filePath}");
        }
    }

    /// <summary>현재 playerData를 JSON으로 저장</summary>
    public void Save()
    {
        string json = JsonUtility.ToJson(playerData, true);
        File.WriteAllText(filePath, json);
        Debug.Log($"[Save] PlayerData saved to {filePath}");
    }

    private PlayerData CreateDefaultData()
    {
        var data = new PlayerData
        {
            playerId = "Player_001",
            nickname = "Tester",
            baseStats = new PlayerBaseStats(),
            equipped = new EquippedData(),
            inventory = new InventoryData(),
            equippedPetIds = new List<string>()
        };

        // 1) 장비 카테고리 기본 슬롯
        data.inventory.equipmentSlots.AddRange(new[]
        {
        new InventorySlot { itemId = "Float", count = 1 },
        new InventorySlot { itemId = "Hook",   count = 1 },
        new InventorySlot { itemId = "Line", count = 1 },
        new InventorySlot { itemId = "Reel",   count = 1 },
        new InventorySlot { itemId = "Rod",   count = 1 }
    });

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
        new InventorySlot { itemId = "Other_1",   count = 10 },
        new InventorySlot { itemId = "Other_2",  count = 8 },
        new InventorySlot { itemId = "Other_3", count = 12 }
    });

        return data;
    }
}
