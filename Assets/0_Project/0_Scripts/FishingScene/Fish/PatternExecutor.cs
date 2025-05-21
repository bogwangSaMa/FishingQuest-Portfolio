using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
    // 런타임 FishEntity 참조
    private FishEntity entity;

    // 패턴 및 가중치 리스트
    private List<FishPatternSO> patterns;
    private List<int> weights;

    // 코루틴 핸들
    private Coroutine patternRoutine;
    private Coroutine activePatternRoutine;
    private Coroutine pullRoutine;
    private Coroutine stunRoutine;

    // 스턴 상태
    private bool isStunned = false;

    [Header("UI Controller")]
    [SerializeField] private BaitUIController baitUIController;

    [Header("Special Pattern")]
    [SerializeField] private FishPatternSO stunPattern;

    /// <summary>
    /// 전투 시작 직전에 호출하여 FishEntity 연결, UI 숨김, 패턴 목록 준비
    /// </summary>
    public void Initialize(FishEntity fishEntity)
    {
        entity = fishEntity;
        baitUIController.HidePatternUI();

        // 패턴 풀 & 가중치 초기화 (entity에서 가져옴)
        var pool = entity.PatternPool;
        patterns = pool.Select(pw => pw.pattern).ToList();
        weights = pool.Select(pw => pw.weight).ToList();
    }

    /// <summary>
    /// 전투 진입 시 호출: UI 켜고 랜덤 패턴 루프 시작
    /// </summary>
    public void Activate()
    {
        baitUIController.ShowPatternUI();
        if (patternRoutine == null)
            patternRoutine = StartCoroutine(RunPatterns());
    }

    /// <summary>
    /// 릴 당김 시작 시 호출
    /// </summary>
    public void StartPulling(float pullSpeed)
    {
        if (pullRoutine == null)
            pullRoutine = StartCoroutine(PullRoutine(pullSpeed));
    }

    /// <summary>
    /// 릴 당김 중단 시 호출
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
    /// 스턴 스킬 발동 시 호출
    /// </summary>
    public void TriggerStun()
    {
        if (isStunned || stunPattern == null) return;

        isStunned = true;
        Debug.Log("스턴 진짜 됨");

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

        stunRoutine = StartCoroutine(RunStun());
    }

    private IEnumerator RunStun()
    {
        baitUIController.SetPatternIcon(stunPattern.icon);
        TensionController.Instance.SetMultiplier(stunPattern.tensionMultiplier);

        yield return StartCoroutine(stunPattern.Execute(this));

        TensionController.Instance.ResetMultiplier();
        isStunned = false;
        stunRoutine = null;
        Activate();
    }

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

    private IEnumerator RunPatterns()
    {
        while (!isStunned && entity != null && entity.CurrentHp > 0)
        {
            int idx = WeightedRandomPicker.SelectIndex(weights);
            var pattern = patterns[idx];

            baitUIController.SetPatternIcon(pattern.icon);
            TensionController.Instance.SetMultiplier(pattern.tensionMultiplier);

            activePatternRoutine = StartCoroutine(pattern.Execute(this));
            yield return activePatternRoutine;
            activePatternRoutine = null;

            TensionController.Instance.ResetMultiplier();
        }
    }

    /// <summary>
    /// 외부에서 FishEntity에 접근해야 할 때 사용
    /// </summary>
    public FishEntity Entity => entity;

    /// <summary>
    /// 내부에서 BaitManager 호출용
    /// </summary>
    public BaitManager BaitManager => BaitManager.Instance;
}
