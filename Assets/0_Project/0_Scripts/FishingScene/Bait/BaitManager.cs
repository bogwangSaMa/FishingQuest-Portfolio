using System.Collections;
using UnityEngine;

public class BaitManager : MonoBehaviour
{
    [Header("Bait Prefab & Line")]
    [SerializeField] private GameObject baitPrefab;
    [SerializeField] private GameObject fishingLinePrefab;

    [Header("Movement Bounds (Local X)")]
    [Tooltip("미끼 로컬 좌표 X 최소값")]
    [SerializeField] private float minLocalX = 6f;
    [Tooltip("미끼 로컬 좌표 X 최대값")]
    [SerializeField] private float maxLocalX = 21f;

    [Header("Positions")]
    [SerializeField] private Transform baitSpawnPoint;
    [SerializeField] private Transform rodEndPoint;

    [Header("Trajectory Settings")]
    [SerializeField] private Vector2 targetPosition;
    [SerializeField] private float flightDuration = 1f;
    [SerializeField] private float peakHeight = 2f;

    private GameObject currentBait;
    private BaitBehavior currentBaitBehavior;
    private BaitTrajectory currentBaitTrajectory;
    private GameObject currentFishingLine;

    private Transform realBaitTransform;

    public static BaitManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public GameObject GetCurrentBait() => currentBait;

    public void SpawnBait()
    {
        // 미끼 생성
        Vector3 spawnPos = baitSpawnPoint.position;
        spawnPos.z = -4.1f;
        currentBait = Instantiate(baitPrefab, spawnPos, Quaternion.identity);

        // realBait를 찾아서 스크립트 연결
        Transform realBait = currentBait.transform.Find("RealBait");
        if (realBait == null)
        {
            Debug.LogError("realBait 오브젝트가 없습니다.");
            return;
        }

        CacheRealBait();

        currentBaitTrajectory = realBait.GetComponent<BaitTrajectory>();
        currentBaitTrajectory.startPosition = spawnPos;
        currentBaitTrajectory.targetPosition = targetPosition;
        currentBaitTrajectory.flightDuration = flightDuration;
        currentBaitTrajectory.peakHeight = peakHeight;
        currentBaitTrajectory.OnTrajectoryComplete += OnBaitLanded;
        currentBaitTrajectory.StartTrajectory();

        currentBaitBehavior = realBait.GetComponent<BaitBehavior>();
        currentBaitBehavior.retrievalPosition = rodEndPoint.position;

        // 이벤트 연결
        currentBaitBehavior.OnBaitSuccess -= HandleBaitSuccess;
        currentBaitBehavior.OnBaitSuccess += HandleBaitSuccess;
        currentBaitBehavior.OnBaitRetrieved -= HandleBaitRetrieved;
        currentBaitBehavior.OnBaitRetrieved += HandleBaitRetrieved;

        // 낚싯줄 생성 및 연결
        currentFishingLine = Instantiate(fishingLinePrefab, rodEndPoint.position, Quaternion.identity);
        var lineCtrl = currentFishingLine.GetComponent<FishingLineController>();
        lineCtrl.rodEndPoint = rodEndPoint;
        lineCtrl.baitTransform = realBait; // 이제 realBait 기준으로 줄 연결
    }

    private void OnBaitLanded()
    {
        currentBaitBehavior.OnLanding();
        FishingEventManager.RaiseBaitLanded(currentBait);
        currentFishingLine?.GetComponent<FishingLineController>()?.BeginCurveTransition();
    }

    private void HandleBaitSuccess() => FishingCycleManager.Instance.EnterBiteState();

    private void HandleBaitRetrieved()
    {
        if (currentBait != null) Destroy(currentBait);
        if (currentFishingLine != null) Destroy(currentFishingLine);
        //FishingEventManager.RaiseFishingCycleEnded();
    }

    public void RetrieveCurrentBait()
    {
        currentBaitBehavior?.RetrieveBait();
        currentFishingLine?.GetComponent<FishingLineController>()?.SnapToStraight();
    }

    public void CacheRealBait()
    {
        if (currentBait != null)
            realBaitTransform = currentBait.transform.Find("RealBait");
    }

    public Vector3 GetCurrentBaitPosition()
    {
        return realBaitTransform != null ? realBaitTransform.position : Vector3.zero;
    }

    public Transform GetCurrentRealBaitTransform()
    {
        return realBaitTransform;
    }
    // RealBait의 로컬 좌표를 가져온다
    public Vector2 GetRealBaitLocalPosition()
    {
        if (realBaitTransform == null) return Vector2.zero;
        return realBaitTransform.localPosition;
    }

    // RealBait의 로컬 좌표를 세팅한다
    public void SetRealBaitLocalPosition(Vector2 pos)
    {
        if (realBaitTransform == null) return;

        // X축만 상한선 안에 머무르도록 강제
        pos.x = Mathf.Clamp(pos.x, minLocalX, maxLocalX);
        realBaitTransform.localPosition = pos;
    }


}