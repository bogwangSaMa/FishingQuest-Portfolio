using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class FishingLineController : MonoBehaviour
{
    [Header("References")]
    [Tooltip("낚싯대 끝 포인트")]
    [SerializeField] public Transform rodEndPoint;
    [Tooltip("미끼(RealBait) Transform")]
    [SerializeField] public Transform baitTransform;
    private LineRenderer lineRenderer;
    private TensionController tensionController;

    [Header("Curve Settings")]
    [Tooltip("곡선을 이루는 세그먼트 개수")]
    [SerializeField] private int segmentCount = 20;
    [Tooltip("최대 처짐량")]
    [SerializeField] private float sagAmount = 2.5f;
    [Tooltip("곡선 전환 속도")]
    [SerializeField] private float sagLerpSpeed = 6f;

    [Header("State Control")]
    [Tooltip("팽팽한 상태 강제")]
    [SerializeField] private bool forceStraight = false;

    private float curveAmount = 0f;
    private bool transitioningToCurve = false;

    [Header("Line Durability")]
    [Tooltip("줄 HP 최대치 (3초 버팀)")]
    [SerializeField] private float maxLineHP = 3f;
    [Tooltip("우측 벽에 붙었을 때 초당 받는 데미지")]
    [SerializeField] private float damagePerSecond = 1f;
    [Tooltip("벽에서 떨어졌을 때 초당 회복량")]
    [SerializeField] private float healPerSecond = 0.2f;
    [Tooltip("로컬 X 기준 우측 벽 위치")]
    [SerializeField] private float rightWallLocalX = 21f;
    [Tooltip("HP 비율에 따른 색 변환 그라디언트 (0=흰,1=빨강)")]
    [SerializeField] private Gradient lineColorGradient;

    private float currentLineHP;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        currentLineHP = maxLineHP;
    }

    private void Start()
    {
        tensionController = TensionController.Instance;
        if (tensionController == null)
            Debug.LogError("TensionController 인스턴스 누락!");
    }



    private void Update()
    {
        if (baitTransform == null)
        {
            Destroy(gameObject);
            return;
        }

        // 1) Curve transition
        if (transitioningToCurve)
        {
            curveAmount = Mathf.MoveTowards(curveAmount, 1f, Time.deltaTime * sagLerpSpeed);
        }

        bool drawStraight = forceStraight || curveAmount < 1e-2f;

        // 2) Draw line
        if (drawStraight)
        {
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, rodEndPoint.position);
            lineRenderer.SetPosition(1, baitTransform.position);
        }
        else
        {
            lineRenderer.positionCount = segmentCount + 1;
            Vector3 start = rodEndPoint.position;
            Vector3 end = baitTransform.position;
            Vector3 control = (start + end) * 0.5f + Vector3.down * sagAmount * curveAmount;

            for (int i = 0; i <= segmentCount; i++)
            {
                float t = i / (float)segmentCount;
                Vector3 pos = (1 - t) * (1 - t) * start
                            + 2 * (1 - t) * t * control
                            + t * t * end;
                lineRenderer.SetPosition(i, pos);
            }
        }

        // 3) Durability: damage/heal and color update
        float localX = baitTransform.localPosition.x;
        bool atRightWall = localX >= rightWallLocalX;

        // 텐션 과부하 여부
        bool tensionOverloaded = tensionController != null && tensionController.IsOverloaded();

        if (atRightWall || tensionOverloaded)
            currentLineHP -= damagePerSecond * Time.deltaTime;
        else
            currentLineHP += healPerSecond * Time.deltaTime;

        currentLineHP = Mathf.Clamp(currentLineHP, 0f, maxLineHP);

        // interpolate color: t=0 when full HP, t=1 when broken
        float tColor = 1f - (currentLineHP / maxLineHP);
        Color c = lineColorGradient != null
            ? lineColorGradient.Evaluate(tColor)
            : Color.Lerp(Color.white, Color.red, tColor);
        lineRenderer.startColor = lineRenderer.endColor = c;

        // 4) Break check
        if (currentLineHP <= 0f)
        {
            Debug.LogWarning("낚싯줄이 끊어졌습니다!");
            BaitManager.Instance.RetrieveCurrentBait();
            FishingCycleManager.Instance.ResetCycle();
            FishingEventManager.RaiseFishingCycleEnded();
            // TODO: 게임 오버/낚시 실패 처리 호출
            enabled = false;
        }
    }

    /// <summary>곡선 전환 시작</summary>
    public void BeginCurveTransition()
    {
        transitioningToCurve = true;
        curveAmount = 0f;
    }

    /// <summary>즉시 직선으로</summary>
    public void SnapToStraight()
    {
        forceStraight = true;
        curveAmount = 0f;
        transitioningToCurve = false;
    }
}
