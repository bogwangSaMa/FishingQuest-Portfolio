using UnityEngine;
using System.IO;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance;
    public PlayerData playerData;

    private string filePath => Path.Combine(Application.persistentDataPath, "player_data.json");

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadOrCreate();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void LoadOrCreate()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            playerData = JsonUtility.FromJson<PlayerData>(json);
        }
        else
        {
            playerData = CreateDefaultPlayerData();
            Save();
        }
    }

    private PlayerData CreateDefaultPlayerData()
    {
        return new PlayerData
        {
            playerId = "player_test",
            nickname = "test",
            baseStats = new PlayerBaseStats(),
            equipped = new EquippedData()
        };
    }

    public void Save()
    {
        string json = JsonUtility.ToJson(playerData, true);
        File.WriteAllText(filePath, json);
    }

    public float GetFinalAttack()
    {
        float baseAttack = playerData.baseStats.attack;

        RodSO rod = EquipmentManager.Instance.GetRod(playerData.equipped.rodId);

        if (rod != null) baseAttack += rod.attack;

        // ±3% 오차 적용
        float offset = Random.Range(-0.03f, 0.03f);
        baseAttack *= 1f + offset;

        return baseAttack;
    }
}

