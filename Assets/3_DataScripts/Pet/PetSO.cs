using System;
using System.Collections.Generic;
using UnityEngine;

public enum PetCategory
{
    Warrior,
    Rogue,
    Mage,
    Priest,
    Hunter,
    Spirit
}

/// <summary>
/// flat과 percent를 분리 관리하는 StatEntry 시스템 사용
/// </summary>
[Serializable]
public class PetTier
{
    [Range(1, 5)]
    public int starCount;              // ★ 단계 (1~5)
    public string tierName;            // 단계별 이름
    [TextArea]
    public string tierDescription;
    public Sprite tierIcon;            // 단계별 아이콘

    [Header("레벨 캡")]
    [Tooltip("이 ★ 단계에서 달성 가능한 최대 레벨")]
    public int maxLevel;               // ★1=20, ★2=30, ...

    [Header("승급 보너스")]
    public List<StatEntry> promotionBonus;    // 승급 시 부여되는 StatEntry 리스트

    [Header("단계별 레벨당 보너스")]
    public List<StatEntry> statsPerLevel;     // 이 단계에서 레벨당 추가되는 StatEntry 리스트

    [Header("패시브 슬롯 개방")]
    [Range(0, 3)]
    public int passiveSlotsUnlocked;   // 언락되는 패시브 슬롯 수
}

[CreateAssetMenu(menuName = "Pet/Pet")]
public class PetSO : ScriptableObject
{
    [Header("식별 및 비주얼")]
    public string id;                  // JSON 매핑 키
    public string petName;             // 펫 이름
    public Sprite icon;                // 기본 아이콘
    [TextArea]
    public string description;

    [Header("스킬")]
    public ActiveSkillSO activeSkill;        // 액티브 스킬
    public List<PassiveSkillSO> passiveSkills;// 최대 3개

    [Header("카테고리 및 기본 보너스")]
    public PetCategory category;
    [Header("기본 보너스 StatEntry 리스트")]
    public List<StatEntry> baseStats;        // flat/percent 분리된 기본 보너스

    [Header("전체 레벨업 보너스 StatEntry 리스트")]
    public List<StatEntry> statsPerLevel;    // 레벨당 보너스

    [Header("단계별 정보 (1★~5★)")]
    public List<PetTier> tiers;        // ★별 maxLevel 및 보너스 포함
}
