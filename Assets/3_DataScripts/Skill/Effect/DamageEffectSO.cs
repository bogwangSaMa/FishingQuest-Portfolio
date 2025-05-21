using UnityEngine;
using System.Collections;

/// <summary>
/// 대미지 효과: 타겟에 데미지 적용
/// </summary>
[CreateAssetMenu(menuName = "Skill/Effect/DamageEffect")]
public class DamageEffectSO : EffectSO
{
    [Tooltip("데미지 배율")] public float damageMultiplier = 1f;
    [Tooltip("추가 타격 횟수")] public int hitCount = 1;

    public override IEnumerator Apply(CombatContext ctx)
    {
        for (int i = 0; i < hitCount; i++)
        {
            int dmg = Mathf.RoundToInt(ctx.BaseAttack * damageMultiplier);
            ctx.Target.TakeDamage(dmg);
            DamageManager.Instance.ShowDamage(ctx.TargetPosition, dmg, false);
            yield return new WaitForSeconds(0.1f);
        }
    }
}