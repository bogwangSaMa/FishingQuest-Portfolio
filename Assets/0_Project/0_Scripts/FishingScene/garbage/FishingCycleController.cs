using UnityEngine;
using System.Collections;

public class FishingCycleController : MonoBehaviour
{
    [Header("Cycle Settings")]
    public int biteCount = 3;                // 입질 횟수
    public float delayBeforeBite = 1f;         // 미끼 생성 후 입질 시작 전 대기 시간
    public float biteInterval = 0.5f;          // 입질 간 간격
    public ParticleSystem splashEffect;        // 베이팅 시 재생할 파티클 효과

    BaitBehavior currentBait;

    void OnEnable()
    {
        FishingEventManager.OnBaitSpawned += HandleBaitSpawned;
    }
    void OnDisable()
    {
        FishingEventManager.OnBaitSpawned -= HandleBaitSpawned;
    }

    void HandleBaitSpawned(GameObject bait)
    {
        currentBait = bait.GetComponent<BaitBehavior>();
        if (currentBait != null)
            StartCoroutine(FishingCycleRoutine());
    }

    IEnumerator FishingCycleRoutine()
    {
        yield return new WaitForSeconds(delayBeforeBite);
        for (int i = 0; i < biteCount; i++)
        {
            //currentBait.PlayBite();
            yield return new WaitForSeconds(biteInterval);
        }
        //currentBait.PlayBating();
        if (splashEffect != null)
            splashEffect.Play();
    }
}
