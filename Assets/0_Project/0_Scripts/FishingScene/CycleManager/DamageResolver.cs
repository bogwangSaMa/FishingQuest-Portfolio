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
        float finalDamage = baseAttack * skill.damageMultiplier;

        Transform baitTransform = FishingCycleManager.Instance.baitManager.GetCurrentRealBaitTransform();
        Vector3 offset = new Vector3(
            skill.effectOffset.x,
            skill.effectOffset.y,
            -5.5f
        );
        effect.Play(skill.overrideController, baitTransform, offset);
        
        effect.OnHit += (pos) =>
        {
            // AnimationEvent_OnHit 발생 시마다 별도 Coroutine으로 데미지 연타 시작
            caller.StartCoroutine(ApplyMultiHit(pos, finalDamage, skill.castCount));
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
        float hitInterval = 0.1f;   // 타격 사이 간격
        float baseOffsetY = 4f;     // 첫 히트의 기본 Y 오프셋
        float incrementY = 1f;      // 히트당 추가 Y 오프셋

        for (int i = 0; i < count; i++)
        {
            if (currentFishHp <= 0 || rewardTriggered) yield break;

            int damage = Mathf.RoundToInt(baseAttack);
            currentFishHp -= damage;

            // 베이트 위치를 받아오고...
            Vector3 hitPosition = FishingCycleManager.Instance?.baitManager?.GetCurrentBaitPosition() ?? pos;
            // i가 0일 땐 baseOffsetY, 1일 땐 baseOffsetY+1, 2일 땐 baseOffsetY+2, ...
            hitPosition.y += baseOffsetY + (i * incrementY);

            // 제자리에서 살짝(0.2f)만 위로 움직이고 사라지도록 riseHeight를 0.2f로 지정
            DamageManager.Instance?.ShowDamage(
                hitPosition,
                damage,
                false,
                /* riseHeight */ 0.2f
            );

            UpdateFishHPUI();

            if (currentFishHp <= 0 && !rewardTriggered)
            {
                rewardTriggered = true;
                FishingCycleManager.Instance?.EnterRewardState(currentFish);
                yield break;
            }

            yield return new WaitForSeconds(hitInterval);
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
            hitPosition.y += 4f;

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
