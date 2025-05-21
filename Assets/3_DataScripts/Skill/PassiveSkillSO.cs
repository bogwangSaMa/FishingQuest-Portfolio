using System.Collections.Generic;

using UnityEngine;

/// <summary>
/// 자동으로 발동되는 패시브 스킬
/// </summary>
[CreateAssetMenu(menuName = "Skill/PassiveSkill")]
public class PassiveSkillSO : SkillSO
{
    [Header("발동 조건 리스트")]
    public List<TriggerSO> triggers;   // 여러 조건 중 하나라도 만족 시 발동

    [Header("효과 목록")]
    public List<EffectSO> effects;

    public override void Activate(CombatContext ctx)
    {
        foreach (var trig in triggers)
        {
            if (trig != null && trig.CheckCondition(ctx))
            {
                foreach (var eff in effects)
                {
                    ctx.Host.StartCoroutine(eff.Apply(ctx));
                }
            }
        }
    }
}
