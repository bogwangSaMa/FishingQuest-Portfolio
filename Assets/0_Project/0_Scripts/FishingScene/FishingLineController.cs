using UnityEngine;

public class FishingLineController : MonoBehaviour
{
    public Transform rodEndPoint;   // 낚싯대 끝 위치
    public Transform baitTransform;  // 낚싯줄이 연결될 미끼(또는 dummy bait) Transform

    [Header("Curve Settings")]
    public int segmentCount = 20;     // 곡선 세그먼트 수 (미끼가 물에 착지한 후에만 사용)
    public float sagAmount = 1f;      // 곡선의 처짐 정도

    private LineRenderer lineRenderer;

    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    void Update()
    {
        if (baitTransform == null)
        {
            Destroy(gameObject);
            return;
        }

        bool drawStraight = false;

        // baitTransform에 직접 BaitBehavior를 찾고, 없으면 부모에서 찾습니다.
        BaitBehavior baitBehavior = baitTransform.GetComponent<BaitBehavior>();
        if (baitBehavior == null && baitTransform.parent != null)
        {
            baitBehavior = baitTransform.parent.GetComponent<BaitBehavior>();
        }

        // 원본 미끼가 물에 착지하여 회수 가능한 상태면 곡선, 그렇지 않으면 직선으로 그립니다.
        if (baitBehavior != null)
        {
            if (!baitBehavior.IsRetrievable || baitBehavior.IsRetrievingAnimation)
                drawStraight = true;
        }
        else
        {
            // BaitBehavior가 없다면 기본적으로 직선으로 처리
            drawStraight = true;
        }

        // 미끼 오브젝트가 비활성 상태면 직선으로 그립니다.
        if (!baitTransform.gameObject.activeSelf)
            drawStraight = true;

        if (drawStraight)
        {
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, rodEndPoint.position);
            lineRenderer.SetPosition(1, baitTransform.position);
            return;
        }

        // drawStraight가 false면, 곡선으로 그립니다.
        lineRenderer.positionCount = segmentCount + 1;
        Vector3 start = rodEndPoint.position;
        Vector3 end = baitTransform.position;
        Vector3 control = (start + end) / 2 + Vector3.down * sagAmount;
        for (int i = 0; i <= segmentCount; i++)
        {
            float t = i / (float)segmentCount;
            Vector3 pos = Mathf.Pow(1 - t, 2) * start + 2 * (1 - t) * t * control + Mathf.Pow(t, 2) * end;
            lineRenderer.SetPosition(i, pos);
        }
    }
}
