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
}

