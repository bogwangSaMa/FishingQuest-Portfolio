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

[Serializable]
public struct PetStats
{
    public int ATK;        // 공격력
    public float DMG;      // 최종 데미지 배율
    public int STR;        // 힘(보조공격력)
    public float CRIT;     // 크리티컬 확률 (0~1)
    public float CRIT_DMG; // 크리티컬 데미지 배율
    public float PEN;      // 방어력 무시 비율 (0~1)
    public int CTRL;       // 제어력 (비공개 스탯)
    public float RARE_C;   // 희귀어 등장 확률 배율
    public float BIG_C;    // 대어 등장 확률 배율
}

[Serializable]
public class PetTier
{
    [Range(1, 5)]
    public int starCount;              // ★ 단계 (1~5)
    public string tierName;            // 단계별 이름
    [TextArea] public string tierDescription; // 단계별 설명
    public Sprite tierIcon;            // 단계별 아이콘 (3★/4★/5★ 등교체 가능)

    [Header("보정치 (임시)")]
    public PetStats promotionBonus;    // 승급 보정치 (초기엔 모두 0, 추후 밸런싱)
    public PetStats statsPerLevel;     // 레벨업 보정치 (초기엔 모두 0, 추후 밸런싱)

    [Header("패시브 슬롯 개방")]
    [Range(0, 3)]
    public int passiveSlotsUnlocked;   // 1★~2★:0개, 3★:1개, 4★:2개, 5★:3개
}

[CreateAssetMenu(menuName = "Pet/Pet")]
public class PetSO : ScriptableObject
{
    [Header("식별 및 비주얼")]
    public string id;                  // JSON 매핑 키
    public string petName;             // 펫 이름
    public Sprite icon;                // 기본 아이콘
    [TextArea] public string description;

/*    [Header("스킬")]
    public SkillSO activeSkill;        // 액티브 스킬
    public List<SkillSO> passiveSkills;// 최대 3개*/

    [Header("스킬")]
    public ActiveSkillSO activeSkill;        // 액티브 스킬
    public List<PassiveSkillSO> passiveSkills;// 최대 3개

    [Header("카테고리 및 기본 스탯")]
    public PetCategory category;
    public PetStats baseStats;         // 기본 보조 스탯
    public PetStats statsPerLevel;     // 레벨업 보정치 (초기엔 0)

    [Header("단계별 정보 (1★~5★)")]
    public List<PetTier> tiers;        // 반드시 tiers.Count == 5 로 설정
}
