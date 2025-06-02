using System.Collections;
using UnityEngine;

/// <summary>
/// 스킬 효과 및 지속 전투 데미지를 처리하여
/// FishEntity에 데미지를 전달하고, UI를 업데이트합니다.
/// </summary>
public class DamageResolver
{
    public static DamageResolver Instance { get; } = new DamageResolver();

    private FishEntity currentFish;
    //private bool rewardTriggered = false; 과거의 잔재. 문제없다면 테스트 할때 없애도록

    private DamageResolver() { }

    /// <summary>
    /// 현재 전투 중인 FishEntity 반환
    /// </summary>
    public FishEntity GetCurrentFightingFish() => currentFish;

    /// <summary>
    /// 새로운 물고기를 전투 대상으로 설정
    /// </summary>
    public void SetCurrentFightingFish(FishEntity fish)
    {
        currentFish = fish;
        //rewardTriggered = false;
    }

    /// <summary>
    /// 스킬 효과 시전 후 애니메이션 이벤트에 따라 데미지 연타 처리
    /// </summary>
    public IEnumerator ApplySkillEffect(MonoBehaviour caller, ActiveSkillSO skill, float baseAttack)
    {
        // 1) 전투 대상(FishEntity)과 위치, 공격력 정보를 Context에 담는다.
        var targetFish = DamageResolver.Instance.GetCurrentFightingFish();
        var ctx = new CombatContext
        {
            Host = caller,
            Target = targetFish,
            BaseAttack = baseAttack,
            TargetPosition = FishingCycleManager.Instance.baitManager.GetCurrentBaitPosition(),
            EventType = TriggerType.Manual,
            Skill = skill
        };

        // 2) ActiveSkillSO에 모든 발동 로직(쿨다운 처리, 이펙트 Apply) 위임
        skill.Activate(ctx);

        // 3) 필요시, 액티브 스킬 효과가 끝날 때까지 대기하거나
        //    혹은 바로 리턴해도 무방하다 (효과 이펙트는 내부에서 코루틴으로 실행됨)
        yield break;
    }


/*    public IEnumerator ApplySkillEffect(MonoBehaviour caller, SkillSO skill, float baseAttack)
    {
        Debug.Log("[ApplySkillEffect] 시작");
        rewardTriggered = false;

        var effect = SkillEffectPool.I.Get();
        float finalDamage = baseAttack * skill.damageMultiplier;

        Transform baitTransform = FishingCycleManager.Instance.baitManager.GetCurrentRealBaitTransform();
        Vector3 offset = new Vector3(skill.effectOffset.x, skill.effectOffset.y, -5.5f);
        effect.Play(skill.overrideController, baitTransform, offset);

        effect.OnHit += (pos) =>
        {
            caller.StartCoroutine(ApplyMultiHit(pos, finalDamage, skill.castCount));
        };

        effect.OnComplete += () =>
        {
            effect.OnHit = null;
            effect.OnComplete = null;
            SkillEffectPool.I.Release(effect);

            if (!rewardTriggered && currentFish != null && currentFish.CurrentHp > 0)
            {
                FishingCycleManager.Instance?.EnterFightingState(currentFish);
            }
        };

        yield return null;
    }*/


/*    /// <summary>
    /// 다중 히트 데미지 처리
    /// </summary>
    private IEnumerator ApplyMultiHit(Vector3 pos, float damageAmount, int count)
    {
        float hitInterval = 0.1f;
        float baseOffsetY = 4f;
        float incrementY = 1f;

        for (int i = 0; i < count; i++)
        {
            if (currentFish == null || currentFish.CurrentHp <= 0 || rewardTriggered)
                yield break;

            int damage = Mathf.RoundToInt(damageAmount);
            currentFish.TakeDamage(damage);

            Vector3 hitPosition = FishingCycleManager.Instance?.baitManager?.GetCurrentBaitPosition() ?? pos;
            hitPosition.y += baseOffsetY + (i * incrementY);

            DamageManager.Instance?.ShowDamage(hitPosition, damage, false, 0.2f);
            UpdateFishHPUI();

            if (currentFish.CurrentHp <= 0 && !rewardTriggered)
            {
                rewardTriggered = true;
                FishingCycleManager.Instance?.EnterRewardState(currentFish);
                yield break;
            }

            yield return new WaitForSeconds(hitInterval);
        }
    }*/

    /// <summary>
    /// 릴 홀드 시 지속 전투 루프
    /// </summary>
    public IEnumerator ApplyFightingDamageLoop(System.Func<bool> isFightingActive)
    {
        float attackInterval = 0.1f;

        while (isFightingActive() && currentFish != null && currentFish.CurrentHp > 0)
        {
            float attack = PlayerController.Instance.GetTotalDamage();
            int damage = Mathf.RoundToInt(attack);
            currentFish.TakeDamage(damage);

            FishingCycleManager.Instance?.energyUIController?.UpdateEnergyByReeling(1f);

            Vector3 hitPosition = FishingCycleManager.Instance?.baitManager?.GetCurrentBaitPosition() ?? Vector3.zero;
            hitPosition.y += 4f;

            DamageManager.Instance?.ShowDamage(hitPosition, damage, false);
            UpdateFishHPUI();

            if (currentFish.CurrentHp <= 0)
            {
                FishingCycleManager.Instance?.EnterRewardState(currentFish);
                yield break;
            }

            yield return new WaitForSeconds(attackInterval);
        }
    }

    /// <summary>
    /// 호스트에서 전투 루프 실행
    /// </summary>
    public Coroutine StartFightingLoop(MonoBehaviour host, System.Func<bool> isFightingActive)
        => host.StartCoroutine(ApplyFightingDamageLoop(isFightingActive));

    /// <summary>
    /// HP UI 업데이트
    /// </summary>
    private void UpdateFishHPUI()
    {
        var ui = FishingCycleManager.Instance?.fightingUI;
        if (ui != null && currentFish != null)
        {
            ui.UpdateFishHP(currentFish.CurrentHp, currentFish.Data.maxHp);
        }
    }
}
