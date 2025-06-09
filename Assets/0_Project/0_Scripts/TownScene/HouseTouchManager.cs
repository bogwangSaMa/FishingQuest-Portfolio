using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems;

[RequireComponent(typeof(TilemapCollider2D))]
public class HouseTouchManager : MonoBehaviour
{
    [Header("집(Tilemap) 판별용 LayerMask")]
    [Tooltip("여기서 지정된 Layer(HouseLayer)에 속한 TilemapCollider2D들만 감지합니다.")]
    public LayerMask houseLayerMask;

    [Header("집 ID")]
    public string houseID;

    [Header("UI 전환용 매니저")]
    public TownUIManager uiManager;  // Inspector에서 할당

    [Header("터치(클릭) vs 드래그 분기 설정")]
    [Tooltip("터치다운 후 이 시간(초) 이상이면 롱프레스 → 클릭 무시")]
    public float maxTapTime = 0.3f;
    [Tooltip("터치다운 후 이동이 이 픽셀(px) 이상이면 드래그로 판단")]
    public float dragThreshold = 10f;

    [Header("하이라이트 색상")]
    [Tooltip("하이라이트할 때 각 Tilemap에 적용할 Tint 색상")]
    public Color highlightColor = new Color(0.8f, 0.8f, 0.8f, 1f);

    // 하이라이트된 Tilemap과 원래 Tint 색상을 저장할 구조
    private struct MapInfo { public Tilemap map; public Color originalColor; }
    private readonly System.Collections.Generic.List<MapInfo> highlightedMaps =
        new System.Collections.Generic.List<MapInfo>();

    // 통합 입력 처리용 상태 변수
    private bool touchHeld = false;
    private bool isDragging = false;
    private float touchStartTime;
    private Vector2 touchStartPos;
    private int activePointerId = -1; // -1 = 마우스
    private Camera mainCamera;

    void Awake() => mainCamera = Camera.main;

    void Update() => HandlePointerUnified();

    //────────────────────────────────────────────────────────────────
    // ① 마우스 + 터치 통합 입력
    //────────────────────────────────────────────────────────────────
    private void HandlePointerUnified()
    {
        // 입력 시작
        if (Input.GetMouseButtonDown(0))
        {
            BeginPointer(Input.mousePosition, -1);
        }
        else if (Input.touchCount > 0 && activePointerId < 0)
        {
            Touch t0 = Input.GetTouch(0);
            if (t0.phase == TouchPhase.Began)
                BeginPointer(t0.position, t0.fingerId);
        }

        if (!touchHeld) return;

        // 진행 / 종료 판단
        Vector2 currentPos = Vector2.zero;
        bool pointerEnded = false;

        if (activePointerId == -1) // 마우스
        {
            if (Input.GetMouseButton(0))
            {
                currentPos = Input.mousePosition;
                if (!isDragging && Vector2.Distance(currentPos, touchStartPos) > dragThreshold)
                    isDragging = true;
            }
            else pointerEnded = true;
        }
        else // 터치
        {
            if (Input.touchCount == 0) pointerEnded = true;
            else
            {
                Touch t = Input.GetTouch(0);
                if (t.fingerId != activePointerId) return;

                currentPos = t.position;
                if (!isDragging &&
                    (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary) &&
                    Vector2.Distance(currentPos, touchStartPos) > dragThreshold)
                    isDragging = true;

                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                    pointerEnded = true;
            }
        }

        if (pointerEnded)
        {
            EndPointer(currentPos);
        }
    }

    private void BeginPointer(Vector2 screenPos, int pointerId)
    {
        touchHeld = true;
        activePointerId = pointerId;
        isDragging = false;
        touchStartPos = screenPos;
        touchStartTime = Time.time;

        // 원본 StartTouch 로직
        StartTouch(screenPos, pointerId);
    }

    private void EndPointer(Vector2 screenPos)
    {
        // 원본 EndTouch 로직
        EndTouch(screenPos);

        // 상태 초기화
        touchHeld = false;
        isDragging = false;
        activePointerId = -1;
    }

    //────────────────────────────────────────────────────────────────
    // 원본 StartTouch (터치/클릭 시작) 로직 그대로
    //────────────────────────────────────────────────────────────────
    private void StartTouch(Vector2 screenPos, int touchId)
    {
        // 화면 좌표 → 월드 좌표
        Vector3 worldPoint = mainCamera.ScreenToWorldPoint(screenPos);
        worldPoint.z = 0f;

        // Raycast로 TilemapCollider2D 감지
        RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero, Mathf.Infinity, houseLayerMask);
        if (hit.collider == null) return;

        var hitCollider = hit.collider.GetComponent<TilemapCollider2D>();
        if (hitCollider == null || !hitCollider.transform.IsChildOf(this.transform)) return;

        // 터치된 셀 좌표
        Tilemap tilemap = hitCollider.GetComponent<Tilemap>();
        Vector3Int cell = tilemap.WorldToCell(worldPoint);
        if (!tilemap.HasTile(cell)) return;

        // 하이라이트
        highlightedMaps.Clear();
        foreach (var map in this.transform.GetComponentsInChildren<Tilemap>())
        {
            foreach (var pos in map.cellBounds.allPositionsWithin)
            {
                if (map.HasTile(pos))
                {
                    highlightedMaps.Add(new MapInfo { map = map, originalColor = map.color });
                    map.color = highlightColor;
                    break;
                }
            }
        }
    }

    //────────────────────────────────────────────────────────────────
    // 원본 EndTouch (터치/클릭 종료) 로직 그대로
    //────────────────────────────────────────────────────────────────
    private void EndTouch(Vector2 screenPos)
    {
        float heldTime = Time.time - touchStartTime;
        if (!isDragging && highlightedMaps.Count > 0 && heldTime <= maxTapTime)
        {
            OnHouseTapped();
        }

        // 하이라이트 복원
        CancelHighlight();
    }

    //────────────────────────────────────────────────────────────────
    // 원본 하이라이트 복원
    //────────────────────────────────────────────────────────────────
    private void CancelHighlight()
    {
        foreach (var info in highlightedMaps)
        {
            info.map.color = info.originalColor;
        }
        highlightedMaps.Clear();
    }

    //────────────────────────────────────────────────────────────────
    // 원본 집 탭 시 로직
    //────────────────────────────────────────────────────────────────
    private void OnHouseTapped()
    {
        if (uiManager != null)
            uiManager.EnterHouse(houseID);
    }
}