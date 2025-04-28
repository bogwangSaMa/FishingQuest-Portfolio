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

    public IEnumerator ApplySkillEffect(MonoBehaviour caller, SkillSO skill, float baseAttack)
    {
        rewardTriggered = false;

        var effect = SkillEffectPool.I.Get();

        Transform baitTransform = FishingCycleManager.Instance.baitManager.GetCurrentRealBaitTransform();
        Vector3 offset = new Vector3(0f, 0f, -5.5f);
        effect.Play(skill.overrideController, baitTransform, offset);

        effect.OnHit += (pos) =>
        {
            // AnimationEvent_OnHit 발생 시마다 별도 Coroutine으로 데미지 연타 시작
            caller.StartCoroutine(ApplyMultiHit(pos, baseAttack, skill.castCount));
        };

        effect.OnComplete += () =>
        {
            effect.OnHit = null;
            effect.OnComplete = null;
            SkillEffectPool.I.Release(effect);

            if (!rewardTriggered && currentFishHp > 0)
            {
                FishingCycleManager.Instance?.EnterFightingState(currentFish);
            }
        };

        yield return null;
    }

    private IEnumerator ApplyMultiHit(Vector3 pos, float baseAttack, int count)
    {
        float hitInterval = 0.1f; // 타격 사이 간격 (0.1초 예시)

        for (int i = 0; i < count; i++)
        {
            if (currentFishHp <= 0 || rewardTriggered) yield break;

            int damage = Mathf.RoundToInt(baseAttack);

            currentFishHp -= damage;

            DamageManager.Instance?.ShowDamage(pos, damage, false);
            UpdateFishHPUI();

            if (currentFishHp <= 0 && !rewardTriggered)
            {
                rewardTriggered = true;
                FishingCycleManager.Instance?.EnterRewardState(currentFish);
                yield break;
            }

            yield return new WaitForSeconds(hitInterval); // 여기서 간격만큼 기다림
        }
    }




    public IEnumerator ApplyFightingDamageLoop(System.Func<bool> isFightingActive)
    {
        float attackInterval = 0.1f;

        var fish = GetCurrentFightingFish();

        while (isFightingActive())
        {
            float attack = PlayerManager.Instance.GetFinalAttack();
            currentFishHp -= attack;

            FishingCycleManager.Instance?.energyUIController?.UpdateEnergyByReeling(1f);

            Vector3 hitPosition = FishingCycleManager.Instance?.baitManager?.GetCurrentBaitPosition() ?? Vector3.zero;

            DamageManager.Instance?.ShowDamage(hitPosition, Mathf.RoundToInt(attack), false);

            UpdateFishHPUI();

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

    public Coroutine StartFightingLoop(MonoBehaviour host, System.Func<bool> isFightingActive)
    {
        return host.StartCoroutine(ApplyFightingDamageLoop(isFightingActive));
    }

    private void UpdateFishHPUI()
    {
        FishingCycleManager.Instance?.fightingUI?.UpdateFishHP(currentFishHp, currentFish?.maxHp ?? 1f);
    }
}
