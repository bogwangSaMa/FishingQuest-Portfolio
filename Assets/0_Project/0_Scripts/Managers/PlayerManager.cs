using UnityEngine;
using System.IO;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance;
    public PlayerStats baseStats;

    private string filePath;

    void Awake()
    {
        // 싱글톤 패턴 적용: Instance가 없으면 현재 오브젝트를 유지, 있으면 파괴
        if (Instance == null)
        {
            Instance = this;
            // 루트 오브젝트로 설정하여 씬 전환 시 파괴되지 않도록 함
            DontDestroyOnLoad(gameObject);

            // 파일 경로 설정 (Application.persistentDataPath 사용)
            filePath = Path.Combine(Application.persistentDataPath, "playerStats.json");

            // 플레이어 스탯 로드 (파일이 없으면 기본 스탯 생성 후 저장)
            LoadPlayerStats();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // persistentDataPath에서 플레이어 스탯을 로드합니다.
    // 파일이 없으면 기본 스탯을 생성하고 저장합니다.
    public void LoadPlayerStats()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            baseStats = JsonUtility.FromJson<PlayerStats>(json);
        }
        else
        {
            baseStats = new PlayerStats
            {
                bigFishProbability = 0.1f,
                rareFishProbability = 0.05f,
                attackPower = 100f
            };
            SavePlayerStats();
        }
    }

    // baseStats를 JSON 형식으로 저장합니다.
    public void SavePlayerStats()
    {
        string json = JsonUtility.ToJson(baseStats, true);
        File.WriteAllText(filePath, json);
    }

    // 예시: 공격력 업데이트 후 스탯 저장
    public void UpdateAttackPower(float delta)
    {
        if (baseStats != null)
        {
            baseStats.attackPower += delta;
            SavePlayerStats();
        }
    }
}

[System.Serializable]
public class PlayerStats
{
    public float bigFishProbability;
    public float rareFishProbability;
    public float attackPower;
}
