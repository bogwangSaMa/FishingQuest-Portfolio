using UnityEngine;

/// <summary>
/// 수동 트리거: 항상 true 반환하여 수동 호출만 검증
/// </summary>
[CreateAssetMenu(menuName = "Skill/Trigger/ManualTrigger")]
public class ManualTriggerSO : TriggerSO
{
    public override bool CheckCondition(CombatContext ctx) => true;
}