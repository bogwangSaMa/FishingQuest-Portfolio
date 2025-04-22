using System.Collections;
using UnityEngine;

/// <summary>
/// 낚시의 전반적인 상태 전환 및 흐름을 관리하는 매니저.
/// 미끼와 관련된 세부 로직은 BaitManager에 위임하여 모듈화를 높임.
/// </summary>
public class FishingCycleManager : MonoBehaviour
{
    public static FishingCycleManager Instance;

    public enum FishingState
    {
        Idle,       // 대기 중
        Casting,    // 캐스팅(미끼 던지는 중)
        WaitingBite,// 미끼 착수 후 물림 대기
        Bite,       // 미끼 물었음
        Bating,     // 미끼를 당기는(회수) 중
        Fighting,   // 물고기와 전투(필요 시 사용)
        Reward,     // 보상 획득
        Ended       // 낚시 종료
    }

    [Header("현재 낚시 상태")]
    [SerializeField] public FishingState currentState = FishingState.Idle;
    public FishingState CurrentState => currentState;

    // 베이팅 타이머 관련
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
    [SerializeField] public TensionController tensionController;

    private DamageResolver damageResolver;
    private Coroutine fightingCoroutine;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        currentState = FishingState.Idle;
        //calculator = new FishingCalculator();
        //damageResolver = new DamageResolver(calculator);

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

    /// <summary>
    /// 릴 버튼 입력(터치/클릭) 시 이벤트 처리
    /// </summary>
    private void HandleReelPressed()
    {
        switch (currentState)
        {
            case FishingState.Idle:
                currentState = FishingState.Casting;
                FishingEventManager.RaiseFishingCycleStarted();
                FindObjectOfType<PlayerAnimationController>()?.PlayCastAnimation();
                return;

            case FishingState.WaitingBite:
                Debug.Log("[Reel] 미끼를 회수하고 낚시 사이클을 종료합니다.");
                currentState = FishingState.Bating;

                FindObjectOfType<PlayerAnimationController>()?.PlayHooksetAnimation();
                baitManager.RetrieveCurrentBait(); // 데미지 없이 회수
                return;

            case FishingState.Bite:
                currentState = FishingState.Bating;
                FindObjectOfType<PlayerAnimationController>()?.PlayHooksetAnimation();

                baitingElapsedTime = Time.time - baitingStartTime;

                float baseAttack = PlayerManager.Instance.GetFinalAttack();
                Vector3 baitPos = baitManager.GetCurrentBaitPosition();

                SkillSO skill = SkillManager.Instance.GetSkillById("skill_bait"); // 예시 ID

                // 전투용 물고기 선정 및 등록
                var fish = FishManager.Instance.GetRandomFish(); // 새 물고기 선택
                DamageResolver.Instance.SetCurrentFightingFish(fish);

                // 데미지 계산 실행
                StartCoroutine(
                    DamageResolver.Instance.ApplySkillDamage(
                        this,
                        skill,
                        baseAttack,
                        baitPos,
                        0.1f,
                        false
                    )
                );

                return;

        }
    }

    private void HandleReelHoldStart()
    {

        if (currentState == FishingState.Fighting)
        {
            var fish = DamageResolver.Instance.GetCurrentFightingFish();
            if (fish != null)
            {
                tensionController.StartReeling(fish.tensionPower);
            }

            var bait = BaitManager.Instance.GetCurrentBait();
            bait?.GetComponentInChildren<FishMovementController>()?.SetPulling(true);

            if (fightingCoroutine == null)
            {
                Vector3 pos = baitManager.GetCurrentBaitPosition();
                fightingCoroutine = DamageResolver.Instance.StartFightingLoop(this,() => currentState == FishingState.Fighting);
            }
        }
    }


    private void HandleReelHoldEnd()
    {
        var bait = BaitManager.Instance.GetCurrentBait();
        bait?.GetComponentInChildren<FishMovementController>()?.SetPulling(false);

        tensionController.StopReeling();
        if (fightingCoroutine != null)
        {
            StopCoroutine(fightingCoroutine);
            fightingCoroutine = null;
        }
    }

    /// <summary>
    /// 미끼가 목표 지점에 착수했을 때(포물선 이동 완료)
    /// 이벤트를 받아 캐스팅 상태에서 WaitingBite로 전환
    /// </summary>
    private void OnBaitLanded(GameObject bait)
    {
        if (currentState == FishingState.Casting)
        {
            currentState = FishingState.WaitingBite;
        }
    }

    /// <summary>
    /// 낚시 사이클이 종료되었을 때(미끼 완전히 회수)
    /// 이벤트를 받아 Ended 상태로 전환
    /// </summary>
    private void OnFishingCycleEnded()
    {
        // Bating 상태에서 미끼가 회수되면 사이클을 종료한다고 가정
        if (currentState == FishingState.Bating)
        {
            ResetCycle();
        }
    }

    /// <summary>
    /// 미끼가 물렸을 때(BaitBehavior에서 OnBaitSuccess 시점),
    /// BaitManager 통해 이 함수를 호출하여 베이팅 타이머 시작
    /// </summary>
    public void EnterBiteState()
    {
        currentState = FishingState.Bite;
        baitingStartTime = Time.time;

        var lineCtrl = FindObjectOfType<FishingLineController>();
        lineCtrl?.SnapToStraight(); // 여기서 줄을 팽팽하게

        Debug.Log("[FishingCycleManager] 상태 전환 → Bite");
    }


    /// <summary>
    /// 낚시 프로세스를 완전히 다시 시작할 때 상태와 수치를 초기화
    /// </summary>
    public void ResetCycle()
    {
        currentState = FishingState.Idle;

        fightingUI.ResetUI();
        skillButtonController.ResetAllCooldowns();
        tensionController.ResetTension();
        energyUIController.ResetEnergy();
        Debug.Log("낚시 사이클 리셋");
    }

    /// <summary>
    /// 물고기를 한번에 처리하고 리워드 창을 출력
    /// </summary>
    public void EnterRewardState(FishSO fish)
    {
        fightingUI.Hide();

        currentState = FishingState.Reward;
        Debug.Log($"[FishingCycleManager] 상태 전환 → Reward ({fish.fishName})");

        // Reward 상태에서만 미끼 회수
        baitManager.RetrieveCurrentBait();

        if (rewardUI != null)
        {
            rewardUI.ShowReward(fish);
        }
        else
        {
            Debug.LogWarning("RewardUIController가 연결되어 있지 않습니다.");
        }
    }


    /// <summary>
    /// Fighting 상태 진입
    /// </summary>
    public void EnterFightingState(FishSO fish)
    {
        if (currentState == FishingState.Fighting) return;

        currentState = FishingState.Fighting;
        Debug.Log($"[FishingCycleManager] 상태 전환 → Fighting ({fish.fishName})");

        fightingUI.Show();

        var bait = baitManager.GetCurrentBait(); // 또는 baitManager.GetCurrentBait()
        bait.GetComponentInChildren<FishMovementController>()?.Activate();
    }
}
