using System.Collections.Generic;

[System.Serializable]
public class PlayerData
{
    public string playerId;
    public string nickname;
    public int level;
    public float exp;
    public PlayerBaseStats baseStats;
    public EquippedData equipped;
    public List<string> equippedPetIds;
    public List<PlayerPetData> playerPets;

    public InventoryData inventory = new InventoryData();

    /// <summary>
    /// 플레이어가 지금 수락해서 진행 중인 퀘스트 목록
    /// </summary>
    public List<PlayerQuestData> activeQuests = new List<PlayerQuestData>();

    /// <summary>
    /// 완료되어 보관 중인 퀘스트 이력
    /// </summary>
    public List<PlayerQuestData> completedQuests = new List<PlayerQuestData>();

    /// <summary>
    /// 플레이어가 지금까지 잡은 물고기 이력
    /// </summary>
    public List<PlayerFishData> caughtFishes = new List<PlayerFishData>();
}

