using UnityEngine;

/// <summary>
/// 스킬 발동 조건을 추상화한 클래스
/// </summary>
public abstract class TriggerSO : ScriptableObject
{
    public TriggerType type;
    public abstract bool CheckCondition(CombatContext ctx);
}

/// <summary>
/// 스킬 발동 이벤트 타입 정의
/// </summary>
public enum TriggerType
{
    Manual,
    OnDealDamage,
    OnEquip,
    OnUnequip
}