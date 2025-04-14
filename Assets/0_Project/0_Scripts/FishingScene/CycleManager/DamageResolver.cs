using System.Collections;
using UnityEngine;

/// <summary>
/// 데미지를 계산하고 적용하며, 연출(DamageManager)을 호출하는 클래스.
/// 데미지 수치 계산은 FishingCalculator에게 위임.
/// 데미지 출력은 DamageManager에게 위임.
/// 전투용 물고기 상태를 내부에서 관리한다.
/// </summary>
public class DamageResolver
{
    private readonly FishingCalculator calculator;

    // 전투 대상 물고기
    private IFishData currentFish;
    private float currentFishHp;

    public DamageResolver(FishingCalculator calculator)
    {
        this.calculator = calculator;
    }

    /// <summary>
    /// 스킬 데미지를 다단히트 방식으로 적용 (Bite 상태에서 사용)
    /// </summary>
    public IEnumerator ApplySkillDamage(
        ISkillData skill,
        float baseAttack,
        Vector3 hitPosition,
        float interval = 0.1f,
        bool isCrit = false)
    {
        float totalDamage = baseAttack * skill.DamageMultiplier * skill.HitCount;
        float damagePerHit = baseAttack * skill.DamageMultiplier;

        //currentFish = FishData.GetRandomFish();
        //currentFishHp = currentFish.MaxHP;

        for (int i = 0; i < skill.HitCount; i++)
        {
            currentFishHp -= damagePerHit;

            DamageManager.Instance?.ShowDamage(
                hitPosition + new Vector3(0, i * 0.5f, 0),
                Mathf.RoundToInt(damagePerHit),
                isCrit
            );

            UpdateFishHPUI();

            yield return new WaitForSeconds(interval);
        }

        Debug.Log($"[ApplySkillDamage] Skill {skill.SkillId} → {currentFish.Name}에게 총 {totalDamage} 피해 (남은 HP: {currentFishHp})");

        if (currentFishHp <= 0)
        {
            FishingCycleManager.Instance?.EnterRewardState(currentFish);
        }
        else
        {
            FishingCycleManager.Instance?.EnterFightingState(currentFish);
        }
    }

    /// <summary>
    /// Fishing 상태에서 릴을 누르고 있는 동안 주기적으로 데미지를 적용.
    /// </summary>
    public IEnumerator ApplyFightingDamageLoop(float baseAttack, Vector3 hitPosition, System.Func<bool> isFightingActive)
    {
        float interval = 0.1f;

        while (isFightingActive())
        {
            if (currentFish == null || currentFishHp <= 0)
            {
                yield break;
            }

            currentFishHp -= baseAttack;

            DamageManager.Instance?.ShowDamage(hitPosition, (int)baseAttack, false);

            UpdateFishHPUI();

            if (currentFishHp <= 0)
            {
                FishingCycleManager.Instance?.EnterRewardState(currentFish);
                yield break;
            }

            yield return new WaitForSeconds(interval);
        }
    }

    /// <summary>
    /// 외부에서 전투용 물고기를 강제로 세팅할 수 있도록 함.
    /// </summary>
    public void SetCurrentFightingFish(IFishData fish)
    {
        currentFish = fish;
        currentFishHp = fish.MaxHP;
    }

    /// <summary>
    /// 코루틴을 외부 MonoBehaviour에서 실행할 수 있도록 도와줌.
    /// </summary>
    public Coroutine StartFightingLoop(MonoBehaviour host, float baseAttack, Vector3 pos, System.Func<bool> isFightingActive)
    {
        return host.StartCoroutine(ApplyFightingDamageLoop(baseAttack, pos, isFightingActive));
    }

    private void UpdateFishHPUI()
    {
        FishingCycleManager.Instance?.fightingUI?.UpdateFishHP(currentFishHp, currentFish?.MaxHP ?? 1f);
    }
}
