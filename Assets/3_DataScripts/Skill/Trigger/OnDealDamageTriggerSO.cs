using UnityEngine;

/// <summary>
/// OnDealDamage 트리거: 대미지 입힐 때 발동
/// </summary>
[CreateAssetMenu(menuName = "Skill/Trigger/OnDealDamageTrigger")]
public class OnDealDamageTriggerSO : TriggerSO
{
    public override bool CheckCondition(CombatContext ctx) => ctx.EventType == TriggerType.OnDealDamage;
}