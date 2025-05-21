using UnityEngine;

[CreateAssetMenu(menuName = "Skill/Trigger/OnEquipTrigger")]
public class OnEquipTriggerSO : TriggerSO
{
    public override bool CheckCondition(CombatContext ctx) =>
        ctx.EventType == TriggerType.OnEquip;
}