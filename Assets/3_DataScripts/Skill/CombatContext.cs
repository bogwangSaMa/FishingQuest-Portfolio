using System;
using UnityEngine;

/// <summary>
/// 스킬 발동 시점의 상황 정보를 담는 컨텍스트 클래스
/// </summary>
public class CombatContext
{
    /// <summary>스킬을 실행(호스트)하는 MonoBehaviour (예: 플레이어, 패턴 실행기 등)</summary>
    public MonoBehaviour Host { get; set; }

    /// <summary>스킬의 대상이 되는 FishEntity</summary>
    public FishEntity Target { get; set; }

    /// <summary>대미지 계산 시 기준이 되는 공격력</summary>
    public float BaseAttack { get; set; }

    /// <summary>스킬 발동 위치 (VFX용)</summary>
    public Vector3 TargetPosition { get; set; }

    /// <summary>발동 이벤트 타입 (패시브 트리거 검사용)</summary>
    public TriggerType EventType { get; set; }

    /// <summary>
    /// SkillManager, DamageResolver 등에서 필요하다면
    /// SkillSO 또는 ActiveSkillSO/PassiveSkillSO 참조를 추가로 둘 수도 있습니다.
    /// </summary>
    public SkillSO Skill { get; set; }
}
