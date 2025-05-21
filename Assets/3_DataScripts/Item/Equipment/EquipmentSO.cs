using System.Collections.Generic;
using UnityEngine;

public enum EquipmentType
{
    Rod, Line, Reel, Hook, Float, Glove, Shoes, Hat, Vest, Pants
}

public enum StatType
{
    ATK,        // 공격력
    DMG,        // 최종 데미지 배율
    STR,        // 힘(보조공격력)
    CRIT,       // 크리티컬 확률 
    CRIT_DMG,   // 크리티컬 데미지
    PEN,        // 방어력 무시
    CTRL,       // 제어력 (비공개 스텟)
    RARE_C,     // 희귀어 등장 확률
    BIG_C       // 대어 등장 확률
}

[System.Serializable]
public class StatValue
{
    public float flat;    // 고정 수치
    public float percent; // 퍼센트 수치
}

[System.Serializable]
public class StatEntry
{
    public StatType type;
    public StatValue value;
}

[CreateAssetMenu(menuName = "Item/Equipment")]
public class EquipmentSO : ItemSO
{
    public EquipmentType equipmentType;

    [Header("기본 스탯")]
    public List<StatEntry> baseStats;

    [Header("잠재 능력 스탯 풀")]
    public List<StatEntry> potentialStatPool;
}
