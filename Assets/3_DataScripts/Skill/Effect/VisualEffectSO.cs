using System.Collections;
using UnityEngine;

/// <summary>
/// 비주얼 효과: AnimatorOverrideController을 사용하여 애니메이션 재생
/// </summary>
[CreateAssetMenu(menuName = "Skill/Effect/VisualEffect")]
public class VisualEffectSO : EffectSO
{
    [Tooltip("대체할 AnimatorOverrideController")] public AnimatorOverrideController overrideController;
    [Tooltip("애니메이션 실행 위치 오프셋 (필요 시 적용)")] public Vector3 offset;

    public override IEnumerator Apply(CombatContext ctx)
    {
        if (ctx.Host.TryGetComponent<Animator>(out var anim) && overrideController != null)
        {
            var original = anim.runtimeAnimatorController;
            anim.runtimeAnimatorController = overrideController;
            anim.SetTrigger("Play");
            yield return null;
            anim.runtimeAnimatorController = original;
        }
        yield break;
    }
}
