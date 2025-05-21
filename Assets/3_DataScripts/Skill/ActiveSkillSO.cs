using System.Collections.Generic;

using UnityEngine;

/// <summary>
/// 수동(버튼 클릭)으로 사용하는 액티브 스킬
/// </summary>
[CreateAssetMenu(menuName = "Skill/ActiveSkill")]
public class ActiveSkillSO : SkillSO
{
    [Header("발동 조건")]
    public TriggerSO manualTrigger;    // Manual 트리거

    [Header("효과 목록")]
    public List<EffectSO> effects;     // 실행할 EffectSO 리스트

    public override void Activate(CombatContext ctx)
    {
        if (manualTrigger == null || manualTrigger.CheckCondition(ctx))
        {
            foreach (var eff in effects)
            {
                ctx.Host.StartCoroutine(eff.Apply(ctx));
            }
        }
    }
}