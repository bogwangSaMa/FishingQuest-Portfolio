using UnityEngine;

[CreateAssetMenu(menuName = "Skill/Trigger/OnUnequipTrigger")]
public class OnUnequipTriggerSO : TriggerSO
{
    public override bool CheckCondition(CombatContext ctx) =>
        ctx.EventType == TriggerType.OnUnequip;
}