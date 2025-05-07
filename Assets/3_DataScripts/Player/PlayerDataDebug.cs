using UnityEngine;
using System.IO;

public class PlayerDataDebug : MonoBehaviour
{
    public static PlayerDataDebug Instance { get; private set; }

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    // PlayerDataManager 로직으로 완전 대체
    public void SavePlayerData()
    {
        PlayerDataManager.Instance.Save();
        Debug.Log("▶ PlayerData saved.");
    }

    public void LoadPlayerData()
    {
        PlayerDataManager.Instance.Load();
        var pd = PlayerDataManager.Instance.playerData;
        //Debug.Log($"▶ PlayerData loaded. Nickname: {pd.nickname}, Inventory slots: {pd.inventory.slots.Count}");
    }

    // 인벤토리 테스트 메서드
    public void AddTestItem(string itemId, int qty)
    {
        bool success = InventoryManager.Instance.AddItem(itemId, qty);
        Debug.Log($"▶ AddItem({itemId}, {qty}) => {success}");
    }

    public void RemoveTestItem(string itemId, int qty)
    {
        bool success = InventoryManager.Instance.RemoveItem(itemId, qty);
        Debug.Log($"▶ RemoveItem({itemId}, {qty}) => {success}");
    }

    public void Additem()
    {
        AddTestItem("1", 1);
    }

    public void Removeitem()
    {
        RemoveTestItem("1", 1);
    }
}
