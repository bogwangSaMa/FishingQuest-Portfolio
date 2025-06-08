using System.Collections.Generic;
using UnityEngine;
// ItemSO가 정의된 네임스페이스를 추가하세요.
// 예: using YourGame.Items;

[System.Serializable]
public struct StatEntryRange
{
    [Tooltip("부여할 스탯 종류")]
    public StatType type;

    [Tooltip("최소 flat 보너스")]
    public float minFlat;
    [Tooltip("최대 flat 보너스")]
    public float maxFlat;

    [Tooltip("최소 percent 보너스")]
    public float minPercent;
    [Tooltip("최대 percent 보너스")]
    public float maxPercent;

    /// <summary>
    /// 범위 내에서 랜덤으로 StatEntry 생성
    /// </summary>
    public StatEntry GetRandomEntry()
    {
        float flat = Random.Range(minFlat, maxFlat);
        float percent = Random.Range(minPercent, maxPercent);
        return new StatEntry(type, flat, percent);
    }
}

[CreateAssetMenu(menuName = "Fish/Fish")]
public class FishSO : ScriptableObject
{
    [Header("기본 정보")]
    public string id;
    public string fishName;
    public Sprite sprite;
    [TextArea] public string description;

    [Header("물리적 특성")]
    [Tooltip("최소크기")]
    public float minSize;
    [Tooltip("최대크기")]
    public float maxSize;
    [Tooltip("이동속도")]
    public float moveSpeed;

    [Header("스탯 정보")]
    public Rarity rarity;
    [Tooltip("체력")]
    public int maxHp;
    [Tooltip("릴 당김 시 텐션 상승량 (물고기의 강함을 나타냄)")]
    public float tensionPower;

    [Header("선호 미끼 (미끼 ID 기준)")]
    public List<string> preferredBaits;

    [Header("드랍 아이템")]
    public List<RewardItem> rewards;

    [Header("보너스 능력치 범위 목록")]
    [Tooltip("이 물고기를 잡으면 플레이어에게 부여될 여러 능력치 범위")]
    public List<StatEntryRange> bonusStatRanges = new List<StatEntryRange>();

    public List<StatEntry> GetRandomBonusStats()
    {
        var list = new List<StatEntry>();
        foreach (var range in bonusStatRanges)
            list.Add(range.GetRandomEntry());
        return list;
    }
    [Header("행동 패턴")]
    public List<PatternWeight> patternPool;

    public float GetRandomSize() => Random.Range(minSize, maxSize);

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
    [Tooltip("획득 가능한 아이템 SO")]
    public ItemSO item;

    [Tooltip("최소 획득 개수")]
    public int minAmount = 1;

    [Tooltip("최대 획득 개수")]
    public int maxAmount = 1;

    [Tooltip("획득 확률 (0~1)")]
    [Range(0f, 1f)]
    public float dropRate = 1.0f;
}

[System.Serializable]
public class PatternWeight
{
    public FishPatternSO pattern;
    public int weight = 1;
}
