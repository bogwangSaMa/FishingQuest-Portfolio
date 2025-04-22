using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Fish/Fish")]
public class FishSO : ScriptableObject
{
    [Header("기본 정보")]
    public string id;
    public string fishName;
    public Sprite sprite;
    [TextArea] public string description;

    [Header("물리적 특성")]
    public float minSize;
    public float maxSize;
    public float moveSpeed;

    [Header("스탯 정보")]
    public Rarity rarity;
    public int maxHp;

    [Tooltip("릴 당김 시 텐션 상승량 (물고기의 강함을 나타냄)")]
    public float tensionPower;

    [Header("선호 미끼 (미끼 ID 기준)")]
    public List<string> preferredBaits;

    [Header("드랍 아이템")]
    public List<RewardItem> rewards;

    [Header("행동 패턴")]
    public List<PatternWeight> patternPool;

    public float GetRandomSize()
    {
        return Random.Range(minSize, maxSize);
    }

    public enum Rarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }
}

[System.Serializable]
public class RewardItem
{
    public string itemId;
    public int minAmount = 1;
    public int maxAmount = 1;
    public float dropRate = 1.0f;
}

[System.Serializable]
public class PatternWeight
{
    public FishPatternSO pattern;
    public int weight = 1;
}
