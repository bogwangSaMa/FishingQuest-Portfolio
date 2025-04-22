using System.Collections;
using UnityEngine;

public class DamageResolver
{
    public static DamageResolver Instance { get; private set; } = new DamageResolver();

    private FishSO currentFish;
    private float currentFishHp;

    private bool rewardTriggered = false;

    public DamageResolver() { }

    public FishSO GetCurrentFightingFish()
    {
        return currentFish;
    }

    public IEnumerator ApplySkillDamage(
        MonoBehaviour caller,
        SkillSO skill,
        float baseAttack,
        Vector3 initialHitPosition,
        float interval = 0.1f,
        bool isCrit = false)
    {
        rewardTriggered = false;

        float damagePerHit = baseAttack * skill.damageMultiplier;
        Vector3 basePosition = initialHitPosition;

        for (int cast = 0; cast < skill.castCount; cast++)
        {
            Vector3 castPosition = basePosition;
            caller.StartCoroutine(RunCastRoutine(skill, damagePerHit, castPosition, interval, isCrit));
            yield return new WaitForSeconds(0.2f);
        }

        // ApplySkillDamage는 상태 전환을 하지 않음 (RunCastRoutine이 책임짐)
    }

    private IEnumerator RunCastRoutine(
        SkillSO skill,
        float damagePerHit,
        Vector3 basePosition,
        float interval,
        bool isCrit)
    {
        for (int hit = 0; hit < skill.hitPerCast; hit++)
        {
            if (currentFishHp <= 0 || rewardTriggered) yield break;

            currentFishHp -= damagePerHit;

            Vector3 currentBaitPos = FishingCycleManager.Instance?.baitManager?.GetCurrentBaitPosition() ?? basePosition;
            Vector3 damagePosition = currentBaitPos + new Vector3(0, hit * 1.0f, 0);

            DamageManager.Instance?.ShowDamage(
                damagePosition,
                Mathf.RoundToInt(damagePerHit),
                isCrit,
                riseHeight: 1.5f,
                duration: 1.0f
            );

            if (hit == 0)
            {
                Debug.Log("스킬 발동됨");
                HitEffectManager.Instance?.PlayEffect(damagePosition);
            }

            UpdateFishHPUI();

            if (currentFishHp <= 0 && !rewardTriggered)
            {
                rewardTriggered = true;
                FishingCycleManager.Instance?.EnterRewardState(currentFish);
                yield break;
            }

            yield return new WaitForSeconds(interval);
        }

        // 만약 끝까지 살아있다면 상태를 전환
        if (!rewardTriggered && currentFishHp > 0)
        {
            FishingCycleManager.Instance?.EnterFightingState(currentFish);
        }
    }

    public IEnumerator ApplyFightingDamageLoop(System.Func<bool> isFightingActive)
    {
        float attackInterval = 0.1f;
        float playerDamageInterval = 0.5f;
        float nextPlayerDamageTime = Time.time + playerDamageInterval;

        var fish = GetCurrentFightingFish(); // fishSO

        while (isFightingActive())
        {
            // 2. 데미지 처리 (릴 데미지)
            float attack = PlayerManager.Instance.GetFinalAttack();
            currentFishHp -= attack;

            // 3. 에너지 게이지 상승
            FishingCycleManager.Instance?.energyUIController?.UpdateEnergyByReeling(1f);

            Vector3 hitPosition = FishingCycleManager.Instance?.baitManager?.GetCurrentBaitPosition() ?? Vector3.zero;

            // 4. 데미지 숫자 출력
            DamageManager.Instance?.ShowDamage(hitPosition, Mathf.RoundToInt(attack), false);

            // 5. 물고기 HP UI 업데이트
            UpdateFishHPUI();

            // 6. 전투 종료 조건
            if (currentFishHp <= 0)
            {
                FishingCycleManager.Instance?.EnterRewardState(currentFish);
                yield break;
            }

            yield return new WaitForSeconds(attackInterval);
        }
    }


    public void SetCurrentFightingFish(FishSO fish)
    {
        currentFish = fish;
        currentFishHp = currentFish.maxHp;
    }

    public Coroutine StartFightingLoop(MonoBehaviour host,System.Func<bool> isFightingActive)
    {
        return host.StartCoroutine(ApplyFightingDamageLoop(isFightingActive));
    }

    private void UpdateFishHPUI()
    {
        FishingCycleManager.Instance?.fightingUI?.UpdateFishHP(currentFishHp, currentFish?.maxHp ?? 1f);
    }
}
