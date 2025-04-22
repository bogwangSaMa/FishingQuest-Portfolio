using UnityEngine;

public class FishingLineController : MonoBehaviour
{
    public Transform rodEndPoint;   // 낚싯대 끝 위치
    public Transform baitTransform; // 미끼 위치

    [Header("곡선 설정")]
    public int segmentCount = 20;
    public float sagAmount = 2.5f;             // 최대 처짐량
    [SerializeField] private float sagLerpSpeed = 6f;

    [Header("상태 제어")]
    public bool forceStraight = false;       // 외부에서 팽팽하게 강제할 때 사용

    private float curveAmount = 0f;          // 0 = 직선, 1 = 최대 곡선
    private bool transitioningToCurve = false;

    private LineRenderer lineRenderer;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    private void Update()
    {
        if (baitTransform == null)
        {
            Destroy(gameObject);
            return;
        }

        // 곡선으로 전환 중이라면 curveAmount 증가
        if (transitioningToCurve)
        {
            curveAmount = Mathf.MoveTowards(curveAmount, 1f, Time.deltaTime * sagLerpSpeed);
        }

        // 팽팽한 상태일 경우 curveAmount 무시
        bool drawStraight = forceStraight || curveAmount < 1e-2f;

        if (drawStraight)
        {
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, rodEndPoint.position);
            lineRenderer.SetPosition(1, baitTransform.position);
            return;
        }

        // 곡선 줄 그리기
        lineRenderer.positionCount = segmentCount + 1;

        Vector3 start = rodEndPoint.position;
        Vector3 end = baitTransform.position;

        Vector3 control = (start + end) / 2f + Vector3.down * sagAmount * curveAmount;

        for (int i = 0; i <= segmentCount; i++)
        {
            float t = i / (float)segmentCount;
            Vector3 pos = Mathf.Pow(1 - t, 2) * start + 2 * (1 - t) * t * control + Mathf.Pow(t, 2) * end;
            lineRenderer.SetPosition(i, pos);
        }
    }

    // 외부에서 호출해서 자연스러운 곡선 전환 시작
    public void BeginCurveTransition()
    {
        transitioningToCurve = true;
        curveAmount = 0f;
    }

    public void SnapToStraight()
    {
        forceStraight = true;
        curveAmount = 0f;
        transitioningToCurve = false;
    }
}
