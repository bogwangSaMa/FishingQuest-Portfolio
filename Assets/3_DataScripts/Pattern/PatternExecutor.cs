using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 물고기 전투 중 행동 패턴을 순차 실행하고,
/// 릴 당김 시 물고기를 끌어오며,
/// 스턴 스킬에 의한 기절 패턴도 지원합니다.
/// BaitUIController를 통해 UI(패턴 아이콘, HP 바)를 제어하고,
/// TensionController.Instance를 통해 텐션 배수를 조절합니다.
/// </summary>
public class PatternExecutor : MonoBehaviour
{
    // FishSO에서 전달된 패턴 리스트와 그 가중치
    private List<FishPatternSO> patterns;
    private List<int> weights;

    // 실행 중인 코루틴 핸들
    private Coroutine patternRoutine;
    private Coroutine activePatternRoutine;
    private Coroutine pullRoutine;
    private Coroutine stunRoutine;

    // 스턴 실행 중 플래그
    private bool isStunned = false;

    [Header("UI Controller")]
    [Tooltip("미끼 위 UI 제어 컴포넌트")]
    [SerializeField] private BaitUIController baitUIController;

    [Header("Special Pattern")]
    [Tooltip("스턴 스킬로 강제 실행할 StunPattern (weight=0으로 설정)")]
    [SerializeField] private FishPatternSO stunPattern;

    /// <summary>
    /// 전투 시작 직전에 호출하여 UI를 숨기고,
    /// FishSO의 patternPool을 읽어 패턴 목록과 가중치를 준비합니다.
    /// </summary>
    public void Initialize(FishSO fish)
    {
        // 전투 전 UI 숨김
        baitUIController.HidePatternUI();

        // 패턴 풀 & 가중치 초기화
        patterns = new List<FishPatternSO>();
        weights = new List<int>();
        foreach (var pw in fish.patternPool)
        {
            patterns.Add(pw.pattern);
            weights.Add(pw.weight);
        }
    }

    /// <summary>
    /// 전투 진입 시 호출하여 UI를 켜고, 랜덤 패턴 루프를 시작합니다.
    /// </summary>
    public void Activate()
    {
        // UI 활성화
        baitUIController.ShowPatternUI();

        // 이미 시작된 패턴 루프가 없으면 시작
        if (patternRoutine == null)
            patternRoutine = StartCoroutine(RunPatterns());
    }

    /// <summary>
    /// 릴 당김 시작 시 호출: PullRoutine만 추가 실행합니다.
    /// </summary>
    public void StartPulling(float pullSpeed)
    {
        if (pullRoutine == null)
            pullRoutine = StartCoroutine(PullRoutine(pullSpeed));
    }

    /// <summary>
    /// 릴에서 손 떼면 호출: PullRoutine만 중단합니다.
    /// </summary>
    public void StopPulling()
    {
        if (pullRoutine != null)
        {
            StopCoroutine(pullRoutine);
            pullRoutine = null;
        }
    }

    /// <summary>
    /// 스턴 스킬 발동 시 호출:
    /// 랜덤 패턴 루프를 멈추고 StunPattern을 실행합니다.
    /// </summary>
    public void TriggerStun()
    {
        if (isStunned || stunPattern == null) return;

        isStunned = true;
        Debug.Log("스턴 진짜 됨");

        // 랜덤 패턴 루프 중단
        if (patternRoutine != null)
        {
            StopCoroutine(patternRoutine);
            patternRoutine = null;
        }
        if (activePatternRoutine != null)
        {
            StopCoroutine(activePatternRoutine);
            activePatternRoutine = null;
        }

        // 스턴 패턴 실행
        stunRoutine = StartCoroutine(RunStun());
    }

    private IEnumerator RunStun()
    {
        // 아이콘 교체
        baitUIController.SetPatternIcon(stunPattern.icon);
        // 텐션 배수는 FishPatternSO의 기본(1×) 그대로
        TensionController.Instance.SetMultiplier(stunPattern.tensionMultiplier);

        // 기절 패턴 실행 (3초 대기)
        yield return StartCoroutine(stunPattern.Execute(this));

        // 배수 복원
        TensionController.Instance.ResetMultiplier();

        isStunned = false;
        stunRoutine = null;

        // 랜덤 패턴 루프 재개
        Activate();
    }

    // 실제 ‘끌어오기’ 루틴 (로컬 좌표 기반)
    private IEnumerator PullRoutine(float pullSpeed)
    {
        Vector2 currentLocal = BaitManager.Instance.GetRealBaitLocalPosition();
        while (true)
        {
            currentLocal += Vector2.left * (pullSpeed * Time.deltaTime);
            BaitManager.Instance.SetRealBaitLocalPosition(currentLocal);
            yield return null;
        }
    }

    // 랜덤 패턴 루프
    private IEnumerator RunPatterns()
    {
        while (!isStunned)
        {
            int idx = WeightedRandomPicker.SelectIndex(weights);
            var pattern = patterns[idx];

            // 아이콘 교체
            baitUIController.SetPatternIcon(pattern.icon);
            // 텐션 배수 설정
            TensionController.Instance.SetMultiplier(pattern.tensionMultiplier);

            // 패턴 실행
            activePatternRoutine = StartCoroutine(pattern.Execute(this));
            yield return activePatternRoutine;
            activePatternRoutine = null;

            // 배수 초기화
            TensionController.Instance.ResetMultiplier();
        }
    }

    /// <summary>Pattern.Execute 내부에서 미끼 위치·로직 제어 시 사용</summary>
    public BaitManager BaitManager => BaitManager.Instance;
}
