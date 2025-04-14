using System.Collections;
using UnityEngine;

/// <summary>
/// 미끼의 물림 루틴, 회수 애니메이션 등만 담당하는 스크립트.
/// 베이팅 성공 시 OnBaitSuccess, 회수 완료 시 OnBaitRetrieved 등의 이벤트로 외부에 알림.
/// </summary>
public class BaitBehavior : MonoBehaviour
{
    [Header("Wave Effect Settings")]
    public GameObject wavePrefab;
    public Vector3 waveOffset = Vector3.zero;

    [Header("Bite Settings")]
    public float biteDelayMin = 2f;
    public float biteDelayMax = 4f;
    public int biteCount = 10;
    public float biteAnimationDuration = 0.1f;
    public float interBiteDelayMin = 0.1f;
    public float interBiteDelayMax = 1.5f;
    public float biteAmplitude = 0.2f;

    [Header("Retrieval Settings")]
    public Vector3 retrievalPosition; // 미끼 회수 위치
    public Transform dummyBait;       // 더미 미끼 (bait 프리팹의 자식 오브젝트)

    private bool isRetrievable = false;
    public bool IsRetrievable => isRetrievable;

    private bool isRetrieving = false;
    public bool IsRetrievingAnimation => isRetrieving;

    /// <summary>
    /// 베이팅 성공 시 발생하는 이벤트 (타이머 시작 등 외부 로직으로 연결)
    /// </summary>
    public System.Action OnBaitSuccess;

    /// <summary>
    /// 미끼 회수 완료 시 발생하는 이벤트
    /// </summary>
    public System.Action OnBaitRetrieved;

    private Renderer baitRenderer;

    private void Awake()
    {
        baitRenderer = GetComponent<Renderer>();
    }

    /// <summary>
    /// 미끼가 물에 착수했을 때(trajectory 완료 후) 호출되며,
    /// 파동 생성과 함께 입질 루틴(BiteRoutine)을 시작하고 회수 가능 상태로 전환합니다.
    /// </summary>
    public void OnLanding()
    {
        SpawnRipple();
        isRetrievable = true;
        StartCoroutine(BiteRoutine());
    }

    private IEnumerator BiteRoutine()
    {
        // 착수 후 초기 대기 시간
        float initialDelay = Random.Range(biteDelayMin, biteDelayMax);
        yield return new WaitForSeconds(initialDelay);

        Vector3 originalPos = transform.position;
        float cumulativeBatingProbability = 0.05f;

        for (int i = 0; i < biteCount; i++)
        {
            // 작게 흔들리는 애니메이션
            float elapsed = 0f;
            bool rippleSpawned = false;
            while (elapsed < biteAnimationDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / biteAnimationDuration;
                float offset = -biteAmplitude * Mathf.Sin(Mathf.PI * t);
                transform.position = originalPos + new Vector3(0, offset, 0);

                if (!rippleSpawned && t >= 0.5f)
                {
                    SpawnRipple();
                    rippleSpawned = true;
                }
                yield return null;
            }
            transform.position = originalPos;

            // 특정 확률로 베이팅 성공
            if (Random.Range(0f, 1f) < cumulativeBatingProbability)
            {
                OnBaitSuccess?.Invoke();
                yield return StartCoroutine(DummyBaitAnimation(originalPos));
                yield break;
            }

            // 반복 시 확률 증가
            cumulativeBatingProbability += 0.20f;

            // 입질 간격
            float delay = Random.Range(interBiteDelayMin, interBiteDelayMax);
            yield return new WaitForSeconds(delay);
        }
    }

    /// <summary>
    /// 베이팅 성공 시, 원본 미끼를 투명하게 만들고 더미 미끼를 이동시키는 연출.
    /// </summary>
    private IEnumerator DummyBaitAnimation(Vector3 originalPos)
    {
        // 원본 미끼 투명화
        if (baitRenderer != null)
        {
            Color col = baitRenderer.material.color;
            col.a = 0.0f;
            baitRenderer.material.color = col;
        }

        // 더미 미끼 아래로 잠기는 표현
        if (dummyBait != null)
        {
            Vector3 startPos = dummyBait.position;
            Vector3 targetPos = startPos + new Vector3(0, -1f, 0);
            float duration = 0.2f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                dummyBait.position = Vector3.Lerp(startPos, targetPos, t);
                yield return null;
            }
            dummyBait.position = targetPos;
        }
    }

    /// <summary>
    /// 외부에서 호출하여 미끼를 회수하는 함수.
    /// </summary>
    public void RetrieveBait()
    {
        if (!isRetrievable) return;
        if (isRetrieving) return;

        isRetrieving = true;
        StopAllCoroutines();
        StartCoroutine(RetrievalAnimation());
    }

    /// <summary>
    /// 미끼를 retrievalPosition으로 이동 후 비활성화시키고,
    /// 회수 완료 이벤트를 호출합니다.
    /// </summary>
    private IEnumerator RetrievalAnimation()
    {
        float duration = 0.5f;
        float elapsed = 0f;
        Vector3 startPos = transform.position;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.position = Vector3.Lerp(startPos, retrievalPosition, t);
            yield return null;
        }

        transform.position = retrievalPosition;
        gameObject.SetActive(false);
        isRetrieving = false;

        // 외부로 회수 완료 알림
        OnBaitRetrieved?.Invoke();
    }

    /// <summary>
    /// 물결(파동) 이펙트 생성.
    /// </summary>
    private void SpawnRipple()
    {
        if (wavePrefab == null) return;

        Vector3 wavePos = transform.position + waveOffset;
        GameObject ripple = Instantiate(wavePrefab, wavePos, Quaternion.identity);
        Destroy(ripple, 0.5f);
    }
}
