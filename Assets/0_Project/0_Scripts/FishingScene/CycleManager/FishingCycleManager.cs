using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
//using UnityEditor.Experimental.GraphView;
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

    // 2초간 입력을 차단할 플래그
    private bool inputBlocked = false;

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
        if (inputBlocked) return;

        switch (currentState)
        {
            case FishingState.Idle:
                currentState = FishingState.Casting;
                FishingEventManager.RaiseFishingCycleStarted();
                FindFirstObjectByType<PlayerAnimationController>()?.PlayCastAnimation();
                return;

            case FishingState.WaitingBite:
                currentState = FishingState.Idle;
                FindFirstObjectByType<PlayerAnimationController>()?.PlayHooksetAnimation();
                baitManager.RetrieveCurrentBait();
                ResetCycle();
                FishingEventManager.RaiseFishingCycleEnded();
                return;

            case FishingState.Bite:
                currentState = FishingState.Bating;
                FindFirstObjectByType<PlayerAnimationController>()?.PlayHooksetAnimation();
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

                var host = FindFirstObjectByType<PlayerAnimationController>();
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
        FindFirstObjectByType<FishingLineController>()
              ?.SnapToStraight();
        Debug.Log("[FishingCycleManager] 상태 전환 → Bite");
    }

    public void ResetCycle()
    {
        // ─────────────────────────────────────────
        // 기존 ResetCycle 로직
        currentState = FishingState.Idle;
        skillButtonController.ResetAllCooldowns();
        TensionController.Instance.StopReeling();
        TensionController.Instance.ResetMultiplier();
        TensionController.Instance.ResetTension();
        energyUIController.ResetEnergy();
        fightingUI.ResetUI();

        var bait = baitManager.GetCurrentBait();
        if (bait != null)
        {
            var baitUI = bait.GetComponent<BaitUIController>();
            if (baitUI != null)
                baitUI.HidePatternUI();
        }
        // ─────────────────────────────────────────

        // 2초간 입력 차단 코루틴 시작
        StartCoroutine(UnblockInputAfterDelay());
    }

    private IEnumerator UnblockInputAfterDelay()
    {
        inputBlocked = true;
        yield return new WaitForSeconds(1.5f);
        inputBlocked = false;
    }

    public void EnterRewardState(FishEntity fishEntity)
    {
        fightingUI.Hide();
        currentState = FishingState.Reward;
        baitManager.RetrieveCurrentBait();

        // fishEntity만 넘겨줍니다
        rewardUI.ShowReward(fishEntity);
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

    /// <summary>
    /// 물고기가 제압되면 호출됩니다.
    /// FishEntity 하나만 넘겨받아서, UI 띄우고, JSON에 기록까지 처리합니다.
    /// </summary>
    public void OnFishDefeated(FishEntity fishEntity)
    {
        // ────────────────────────────────────────────────
        // 1) 인벤토리에 드랍 아이템 추가
        // ────────────────────────────────────────────────
        foreach (var (item, count) in fishEntity.Drops)
        {
            // item.id 와 count 를 넘겨서 슬롯에 추가 & 자동 저장
            if (count > 0)
                InventoryManager.Instance.AddItem(item.id, count);
        }

        // ────────────────────────────────────────────────
        // 2) 보상 UI 띄우기
        // ────────────────────────────────────────────────
        EnterRewardState(fishEntity);

        // ────────────────────────────────────────────────
        // 3) 플레이어 JSON에 낚은 물고기 기록
        // ────────────────────────────────────────────────
        var record = new PlayerFishData
        {
            instanceId = System.Guid.NewGuid().ToString(),
            fishId = fishEntity.Data.id,
            fishName = fishEntity.FishName,
            rarity = fishEntity.Rarity,
            length = fishEntity.Size,
            bonusStats = fishEntity.BonusStats.ToList()
        };


        // 1) 플레이어 데이터에 기록
        PlayerDataManager.Instance.RecordCaughtFish(record);

        // 2) QuestManager에도 알림 (필요하면)
        QuestManager.Instance.OnFishDefeated(fishEntity);
    }
}
