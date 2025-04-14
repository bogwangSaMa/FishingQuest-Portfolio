using System.Collections;
using UnityEngine;

public class PlayerCastingController : MonoBehaviour
{
    [Header("Animation Settings")]
    public Animator playerAnimator;                  // 플레이어 애니메이터
    public string castTriggerName = "Cast";          // 캐스팅 트리거
    public string hooksetTriggerName = "Hookset";      // 회수(후킹셋) 트리거

    [Header("Bait Settings")]
    public GameObject baitPrefab;                    // 미끼 프리팹
    public Transform baitSpawnPoint;                 // 미끼 생성 위치
    public float flightDuration = 1.0f;              // 미끼 비행 시간
    public Vector2 targetPosition;                   // 미끼 도착 목표 위치
    public float peakHeight = 2.0f;                  // 미끼 비행 시 최고 높이

    [Header("Fishing Line Settings")]
    public GameObject fishingLinePrefab;             // 낚싯줄 프리팹
    public Transform rodEndPoint;                    // 낚싯대 끝 위치

    private GameObject currentBait;                  // 현재 미끼 오브젝트
    private GameObject currentFishingLine;           // 현재 낚싯줄 오브젝트
    private bool baitActive = false;                 // 미끼가 던져진 상태 여부
    private bool canReceiveReelInput = true;         // 미끼가 물에 착지한 후에만 릴 입력 수신
    private bool isHooksetPlaying = false;           // hookset(회수) 애니메이션 실행 중 여부

    void OnEnable()
    {
        FishingEventManager.OnReelPressed += HandleReelPressed;
        FishingEventManager.OnBaitLanded += OnBaitLanded;
    }
    void OnDisable()
    {
        FishingEventManager.OnReelPressed -= HandleReelPressed;
        FishingEventManager.OnBaitLanded -= OnBaitLanded;
    }

    void HandleReelPressed()
    {
        // hookset 애니메이션 실행 중이면 입력 무시
        if (isHooksetPlaying)
            return;

        // 미끼가 물에 착지하기 전에는 입력 무시
        if (!canReceiveReelInput)
            return;

        // 이미 미끼가 던져진 상태라면 (baitActive == true)
        if (baitActive)
        {
            if (currentBait != null)
            {
                BaitBehavior baitBehavior = currentBait.GetComponent<BaitBehavior>();
                // 미끼가 회수 가능 상태라면 회수 실행
                if (baitBehavior != null && baitBehavior.IsRetrievable)
                {
                    isHooksetPlaying = true; // 회수 애니메이션 진행 중으로 상태 전환
                    baitBehavior.OnBaitRetrieved += ResetBaitState;
                    baitBehavior.RetrieveBait();
                    playerAnimator.SetTrigger(hooksetTriggerName);
                    canReceiveReelInput = false;
                    return;
                }
                else
                {
                    return;
                }
            }
            else
            {
                // 상태 불일치 발생 시 초기화만 수행
                ResetBaitState();
                return;
            }
        }
        // 미끼가 없는 상태라면 캐스팅 실행 (Idle 상태에서 Cast 입력)
        if (!baitActive)
        {
            FishingEventManager.RaiseFishingCycleStarted();
            baitActive = true;
            playerAnimator.SetTrigger(castTriggerName);
            canReceiveReelInput = false;
        }
    }

    void OnBaitLanded(GameObject bait)
    {
        if (currentBait == bait)
            canReceiveReelInput = true;
    }

    public void SpawnBait()
    {
        Vector3 spawnPos = baitSpawnPoint.position;
        spawnPos.z = -4f;
        currentBait = Instantiate(baitPrefab, spawnPos, Quaternion.identity);

        BaitBehavior baitBehavior = currentBait.GetComponent<BaitBehavior>();
        if (baitBehavior != null)
            baitBehavior.retrievalPosition = rodEndPoint.position;

        BaitTrajectory bt = currentBait.GetComponent<BaitTrajectory>();
        if (bt != null)
        {
            bt.startPosition = spawnPos;
            bt.targetPosition = targetPosition;
            bt.flightDuration = flightDuration;
            bt.peakHeight = peakHeight;
            bt.StartTrajectory();
        }

        currentFishingLine = Instantiate(fishingLinePrefab, rodEndPoint.position, Quaternion.identity);
        FishingLineController flc = currentFishingLine.GetComponent<FishingLineController>();
        if (flc != null)
        {
            flc.rodEndPoint = rodEndPoint;
            // bait 프리팹의 자식 중 "dummybait" 이름의 오브젝트를 찾아 할당
            Transform dummyBaitTransform = currentBait.transform.Find("dummybait");
            if (dummyBaitTransform != null)
                flc.baitTransform = dummyBaitTransform;
            else
                flc.baitTransform = currentBait.transform;
        }
    }

    // 미끼와 낚싯줄을 제거하고 상태를 초기화하며, 낚시 사이클 종료 이벤트를 발생시킵니다.
    void ResetBaitState()
    {
        baitActive = false;
        isHooksetPlaying = false;
        if (currentBait != null)
        {
            Destroy(currentBait);
            currentBait = null;
        }
        if (currentFishingLine != null)
        {
            Destroy(currentFishingLine);
            currentFishingLine = null;
        }
        // UI가 완전히 복귀되는 시간(0.5초) 후에 릴 입력을 활성화
        StartCoroutine(EnableReelInputAfterDelay(0.5f));
        FishingEventManager.RaiseFishingCycleEnded();
    }

    IEnumerator EnableReelInputAfterDelay(float delay)
    {
        canReceiveReelInput = false;
        yield return new WaitForSeconds(delay);
        canReceiveReelInput = true;
    }

}
