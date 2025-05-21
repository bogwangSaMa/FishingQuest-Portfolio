using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// 기존 DamageResolver.ApplySkillEffect + ApplyMultiHit 로직을
/// 하나의 EffectSO 안에 그대로 포장한 클래스입니다.
/// 이 하나만 ActiveSkillSO.effects 에 넣으면, 스킬 발동 시 예전 동작대로 VFX, 멀티히트, 좌표 보정, 전투 재진입까지 모두 처리됩니다.
/// </summary>
[CreateAssetMenu(menuName = "Skill/Effect/LegacySkillEffect")]
public class LegacySkillEffectSO : EffectSO
{
    [Header("원래 SkillSO 필드 복사")]
    public AnimatorOverrideController overrideController;
    public Vector2 effectOffset;
    public float damageMultiplier = 1f;
    public int castCount = 1;

    public override IEnumerator Apply(CombatContext ctx)
    {
        // 1) 이펙트 가져오기
        var effect = SkillEffectPool.I.Get();

        // 2) 데미지량 계산 (baseAttack * multiplier)
        float finalDamage = ctx.BaseAttack * damageMultiplier;

        // 3) 기존처럼 이펙트 실행
        Transform baitTransform = FishingCycleManager.Instance.baitManager.GetCurrentRealBaitTransform();
        Vector3 offset3D = new Vector3(effectOffset.x, effectOffset.y, -5.5f);
        effect.Play(overrideController, baitTransform, offset3D);

        bool rewardTriggered = false;
        FishEntity fish = ctx.Target;

        // 4) OnHit 이벤트로 다중 히트 연결
        effect.OnHit += pos =>
        {
            ctx.Host.StartCoroutine(ApplyMultiHit(pos, finalDamage, castCount, fish, () => rewardTriggered = true));
        };

        // 5) OnComplete 이벤트로 전투 재진입 및 풀업
        effect.OnComplete += () =>
        {
            effect.OnHit = null;
            effect.OnComplete = null;
            SkillEffectPool.I.Release(effect);

            if (!rewardTriggered && fish != null && fish.CurrentHp > 0)
                FishingCycleManager.Instance.EnterFightingState(fish);
        };

        yield break;
    }

    private IEnumerator ApplyMultiHit(Vector3 pos, float damageAmount, int count, FishEntity fish, Action onReward)
    {
        float hitInterval = 0.1f;
        float baseOffsetY = 4f;
        float incrementY = 1f;

        for (int i = 0; i < count; i++)
        {
            if (fish == null || fish.CurrentHp <= 0 || onReward == null) yield break;

            int dmg = Mathf.RoundToInt(damageAmount);
            fish.TakeDamage(dmg);

            Vector3 hitPos = FishingCycleManager.Instance.baitManager.GetCurrentBaitPosition();
            hitPos.y += baseOffsetY + (i * incrementY);

            DamageManager.Instance.ShowDamage(hitPos, dmg, false, 0.2f);
            FishingCycleManager.Instance.fightingUI.UpdateFishHP(fish.CurrentHp, fish.Data.maxHp);

            if (fish.CurrentHp <= 0)
            {
                onReward();
                FishingCycleManager.Instance.EnterRewardState(fish);
                yield break;
            }

            yield return new WaitForSeconds(hitInterval);
        }
    }
}
