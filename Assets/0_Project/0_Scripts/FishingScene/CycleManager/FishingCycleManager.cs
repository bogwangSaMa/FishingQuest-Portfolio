using System.Collections;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

/// <summary>
/// 낚시의 전반적인 상태 전환 및 흐름을 관리하는 매니저.
/// 미끼와 관련된 세부 로직은 BaitManager에 위임하여 모듈화를 높임.
/// 수정: FishSO 대신 FishEntity 사용하도록 변경
/// </summary>
public class FishingCycleManager : MonoBehaviour
{
    public static FishingCycleManager Instance;

    public enum FishingState
    {
        Idle,
        Casting,
        WaitingBite,
        Bite,
        Bating,
        Fighting,
        Reward,
        Ended
    }

    [Header("현재 낚시 상태")]
    [SerializeField] private FishingState currentState = FishingState.Idle;
    public FishingState CurrentState => currentState;

    private float baitingStartTime = 0f;
    private float baitingElapsedTime = 0f;
    public float BaitingStartTime => baitingStartTime;
    public float BaitingElapsedTime => baitingElapsedTime;

    [Header("매니저/데이터 참조")]
    [SerializeField] public BaitManager baitManager;
    [SerializeField] private FishingCalculator calculator;
    [SerializeField] private RewardUIController rewardUI;
    [SerializeField] public FightingUIController fightingUI;
    [SerializeField] public EnergyUIController energyUIController;
    [SerializeField] public SkillButtonController skillButtonController;

    [Header("프리팹 설정")]
    [SerializeField] private GameObject fishEntityPrefab;  // FishEntity 프리팹

    private DamageResolver damageResolver;
    private Coroutine fightingCoroutine;

    private void Awake()
    {
        Instance = this;
        damageResolver = DamageResolver.Instance;
    }

    private void Start()
    {
        currentState = FishingState.Idle;
        FishingEventManager.OnReelPressed += HandleReelPressed;
        FishingEventManager.OnBaitLanded += OnBaitLanded;
        FishingEventManager.OnFishingCycleEnded += OnFishingCycleEnded;
        FishingEventManager.OnReelHoldStart += HandleReelHoldStart;
        FishingEventManager.OnReelHoldEnd += HandleReelHoldEnd;
    }

    private void OnDestroy()
    {
        FishingEventManager.OnReelPressed -= HandleReelPressed;
        FishingEventManager.OnBaitLanded -= OnBaitLanded;
        FishingEventManager.OnFishingCycleEnded -= OnFishingCycleEnded;
        FishingEventManager.OnReelHoldStart -= HandleReelHoldStart;
        FishingEventManager.OnReelHoldEnd -= HandleReelHoldEnd;
    }

    private void HandleReelPressed()
    {
        switch (currentState)
        {
            case FishingState.Idle:
                currentState = FishingState.Casting;
                FishingEventManager.RaiseFishingCycleStarted();
                Object.FindFirstObjectByType<PlayerAnimationController>()?.PlayCastAnimation();
                return;

            case FishingState.WaitingBite:
                currentState = FishingState.Bating;
                Object.FindFirstObjectByType<PlayerAnimationController>()?.PlayHooksetAnimation();
                baitManager.RetrieveCurrentBait();
                return;

            case FishingState.Bite:
                currentState = FishingState.Bating;
                Object.FindFirstObjectByType<PlayerAnimationController>()?.PlayHooksetAnimation();
                baitingElapsedTime = Time.time - baitingStartTime;

                float baseAttack = PlayerController.Instance.GetTotalDamage();
                // 이전코드임
                //ActiveSkillSO skill = SkillManager.Instance.GetSkillById("skill_bait");

                // 새거임
                ActiveSkillSO skill = SkillManager.Instance.GetSkillById("AS_Bait");

                // FishEntity 생성 및 등록
                var so = FishManager.Instance.GetRandomFish();
                var fishGO = Instantiate(fishEntityPrefab);
                var fishEntity = fishGO.GetComponent<FishEntity>();
                fishEntity.Initialize(so);
                damageResolver.SetCurrentFightingFish(fishEntity);

                // 전투 진입
                EnterFightingState(fishEntity);

                // 스킬 효과 적용
                /*                StartCoroutine(
                                    damageResolver.ApplySkillEffect(
                                        this,
                                        skill,
                                        baseAttack
                                    )
                                );*/

                var host = Object.FindFirstObjectByType<PlayerAnimationController>();
                var ctx = new CombatContext
                {
                    Host = host,
                    Target = fishEntity,
                    BaseAttack = baseAttack,
                    TargetPosition = baitManager.GetCurrentBaitPosition(),
                    EventType = TriggerType.Manual,
                    Skill = skill
                };
                skill.Activate(ctx);
                return;
        }
    }

    private void HandleReelHoldStart()
    {
        if (currentState == FishingState.Fighting)
        {
            // tension 처리
            var fishEntity = damageResolver.GetCurrentFightingFish();
            TensionController.Instance.StartReeling(fishEntity.TensionPower);

            // Pull 로직
            var bait = baitManager.GetCurrentBait();
            var executor = bait.GetComponentInChildren<PatternExecutor>();
            if (executor != null)
            {
                executor.StartPulling(1);
            }

            // 전투 루프
            if (fightingCoroutine == null)
            {
                fightingCoroutine = damageResolver.StartFightingLoop(
                    this,
                    () => currentState == FishingState.Fighting
                );
            }
        }
    }

    private void HandleReelHoldEnd()
    {
        TensionController.Instance.StopReeling();
        var bait = baitManager.GetCurrentBait();
        var executor = bait.GetComponentInChildren<PatternExecutor>();
        executor?.StopPulling();

        if (fightingCoroutine != null)
        {
            StopCoroutine(fightingCoroutine);
            fightingCoroutine = null;
        }
    }

    private void OnBaitLanded(GameObject bait)
    {
        if (currentState == FishingState.Casting)
            currentState = FishingState.WaitingBite;
    }

    private void OnFishingCycleEnded()
    {
        if (currentState == FishingState.Bating)
            ResetCycle();
    }

    public void EnterBiteState()
    {
        currentState = FishingState.Bite;
        baitingStartTime = Time.time;
        Object.FindFirstObjectByType<FishingLineController>()
              ?.SnapToStraight();
        Debug.Log("[FishingCycleManager] 상태 전환 → Bite");
    }

    public void ResetCycle()
    {
        currentState = FishingState.Idle;
        skillButtonController.ResetAllCooldowns();
        TensionController.Instance.StopReeling();
        TensionController.Instance.ResetMultiplier();
        TensionController.Instance.ResetTension();
        energyUIController.ResetEnergy();
        fightingUI.ResetUI();
        Debug.Log("낚시 사이클 리셋");

        // 파괴된 오브젝트가 아닌지 확인하려면 'if (bait)'를 사용
        var bait = baitManager.GetCurrentBait();
        if (bait != null && bait)  // Unity의 == 연산자가 Destroyed 객체도 null로 간주
        {
            var baitUI = bait.GetComponent<BaitUIController>();
            if (baitUI != null)
                baitUI.HidePatternUI();
        }
    }

    public void EnterRewardState(FishEntity fishEntity)
    {
        fightingUI.Hide();
        currentState = FishingState.Reward;
        Debug.Log($"[FishingCycleManager] 상태 전환 → Reward ({fishEntity.FishName})");

        baitManager.RetrieveCurrentBait();
        rewardUI.ShowReward(fishEntity.Data);
    }

    public void EnterFightingState(FishEntity fishEntity)
    {
        if (currentState == FishingState.Fighting) return;
        currentState = FishingState.Fighting;
        fightingUI.Show();

        var bait = baitManager.GetCurrentBait();
        var executor = bait.GetComponentInChildren<PatternExecutor>();
        executor.Initialize(fishEntity);
        executor.Activate();
    }
}
