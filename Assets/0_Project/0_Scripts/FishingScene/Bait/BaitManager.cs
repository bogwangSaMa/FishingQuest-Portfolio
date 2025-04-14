using UnityEngine;

/// <summary>
/// BaitTrajectory와 BaitBehavior를 통합 관리하는 매니저.
/// 미끼를 생성/설정하고, 각 이벤트를 받아 상위 매니저(FishingCycleManager 등)에 알려주거나
/// FishingEventManager를 호출하는 식으로 연결합니다.
/// </summary>
public class BaitManager : MonoBehaviour
{
    [Header("Bait Prefab & Line")]
    [SerializeField] private GameObject baitPrefab;         // 미끼 프리팹
    [SerializeField] private GameObject fishingLinePrefab;  // 낚싯줄 프리팹

    [Header("Positions")]
    [SerializeField] private Transform baitSpawnPoint;  // 미끼 스폰 위치
    [SerializeField] private Transform rodEndPoint;     // 낚싯대 끝 위치

    [Header("Trajectory Settings")]
    [SerializeField] private Vector2 targetPosition;  // 미끼가 떨어질 위치(x,y)
    [SerializeField] private float flightDuration = 1f;
    [SerializeField] private float peakHeight = 2f;

    private GameObject currentBait;          // 현재 생성된 미끼
    private BaitBehavior currentBaitBehavior;
    private BaitTrajectory currentBaitTrajectory;
    private GameObject currentFishingLine;
    public static BaitManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject); // 중복 방지
    }

    /// <summary>
    /// 미끼를 생성하고 Trajectory/BaitBehavior를 초기화합니다.
    /// </summary>
    public void SpawnBait()
    {
        // 미끼 생성
        Vector3 spawnPos = baitSpawnPoint.position;
        spawnPos.z = -4f; // z 고정 예시
        currentBait = Instantiate(baitPrefab, spawnPos, Quaternion.identity);

        // Trajectory 설정
        currentBaitTrajectory = currentBait.GetComponent<BaitTrajectory>();
        currentBaitTrajectory.startPosition = spawnPos;
        currentBaitTrajectory.targetPosition = targetPosition;
        currentBaitTrajectory.flightDuration = flightDuration;
        currentBaitTrajectory.peakHeight = peakHeight;

        // Trajectory 완료 이벤트 연결
        currentBaitTrajectory.OnTrajectoryComplete += OnBaitLanded;

        // BaitBehavior 설정
        currentBaitBehavior = currentBait.GetComponent<BaitBehavior>();
        currentBaitBehavior.retrievalPosition = rodEndPoint.position;

        // 베이팅 성공 이벤트 → 상위 매니저(FishingCycleManager 등)가 처리할 수 있도록 알림
        currentBaitBehavior.OnBaitSuccess -= HandleBaitSuccess;
        currentBaitBehavior.OnBaitSuccess += HandleBaitSuccess;
        // 회수 완료 이벤트
        currentBaitBehavior.OnBaitRetrieved -= HandleBaitRetrieved;
        currentBaitBehavior.OnBaitRetrieved += HandleBaitRetrieved;

        // 낚싯줄 생성 & 연결
        currentFishingLine = Instantiate(fishingLinePrefab, rodEndPoint.position, Quaternion.identity);
        var lineCtrl = currentFishingLine.GetComponent<FishingLineController>();
        lineCtrl.rodEndPoint = rodEndPoint;
        var dummyBaitTransform = currentBait.transform.Find("dummybait");
        lineCtrl.baitTransform = (dummyBaitTransform != null) ? dummyBaitTransform : currentBait.transform;

        // Trajectory 시작
        currentBaitTrajectory.StartTrajectory();
    }

    /// <summary>
    /// Trajectory가 끝났을 때 호출되어, BaitBehavior.OnLanding을 실행하고 이벤트를 발생시킵니다.
    /// </summary>
    private void OnBaitLanded()
    {
        // 미끼가 물에 착수되었으니 BaitBehavior의 OnLanding 호출
        currentBaitBehavior.OnLanding();

        // 낚시 시스템 전체에 알림(기존 FishingEventManager 사용 예)
        FishingEventManager.RaiseBaitLanded(currentBait);
    }

    /// <summary>
    /// BaitBehavior 내부에서 베이팅이 성공했을 때 발생하는 이벤트 핸들러.
    /// 여기서 FishingCycleManager에 타이머 시작을 알리거나, 
    /// 다른 로직을 호출할 수 있습니다.
    /// </summary>
    private void HandleBaitSuccess()
    {
        FishingCycleManager.Instance.EnterBiteState();
    }

    /// <summary>
    /// 미끼가 회수되어 파기될 때 호출되는 이벤트 핸들러.
    /// </summary>
    private void HandleBaitRetrieved()
    {
        // 미끼와 낚싯줄 제거
        if (currentBait != null) Destroy(currentBait);
        if (currentFishingLine != null) Destroy(currentFishingLine);

        // FishingCycleManager 등에 사이클 종료 알림
        FishingEventManager.RaiseFishingCycleEnded();

        // 더 이상 필요 없다면 BaitManager를 disable하거나,
        // 낚시 사이클을 다시 Idle로 돌린다든지, 필요한 로직 추가
    }

    /// <summary>
    /// 외부에서 미끼를 회수하고 싶을 때 호출하는 함수.
    /// </summary>
    public void RetrieveCurrentBait()
    {
        if (currentBaitBehavior != null)
        {
            currentBaitBehavior.RetrieveBait();
        }
    }
    /// <summary>
    /// 미끼의 위치를 가져오는 함수
    /// </summary>
    public Vector3 GetCurrentBaitPosition()
    {
        if (currentBait != null)
            return currentBait.transform.position;

        return Vector3.zero; // fallback
    }
}
