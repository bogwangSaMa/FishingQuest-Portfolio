using System;
using System.Collections.Generic;

[Serializable]
public class PlayerFishData
{
    public string instanceId;            // 고유 인스턴스 ID
    public string fishId;                // FishSO.id
    public string fishName;              // 물고기 이름
    public FishSO.Rarity rarity;         // 레어도
    public float length;                 // 잡은 길이
    public List<StatEntry> bonusStats;   // 부여된 보너스 스탯 리스트

    public PlayerFishData() { }
}
