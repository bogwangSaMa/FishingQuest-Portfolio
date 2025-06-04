using UnityEngine;
using UnityEngine.Tilemaps;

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

/*    [Header("전환할 대상 Grid")]
    public GameObject gridMain;       // 외부 맵이 들어 있는 게임오브젝트 (Grid_Main)
    public GameObject gridInterior;   // 집 내부가 들어 있는 게임오브젝트 (Grid_HouseInterior)*/

    // 하이라이트된 Tilemap과 원래 Tint 색상을 저장할 구조
    private struct MapInfo
    {
        public Tilemap map;
        public Color originalColor;
    }
    private System.Collections.Generic.List<MapInfo> highlightedMaps
        = new System.Collections.Generic.List<MapInfo>();

    // 상태 변수
    private bool touchHeld = false;  // 터치(클릭)가 시작되었는지
    private bool isDragging = false;  // 드래그로 분기됐는지
    private float touchStartTime;          // 터치(클릭) 시작 시각
    private Vector2 touchStartPos;           // 터치(클릭) 시작 화면 좌표
    private int activeTouchId = -1;     // 터치 ID (멀티터치 시 첫 번째만 처리)
    private Camera mainCamera;

    void Awake()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
#if UNITY_EDITOR
        HandleMouseInput();
#else
        HandleTouchInput();
#endif
    }

    #region ▶ 마우스 입력 (에디터/PC 테스트)
    private void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            StartTouch(Input.mousePosition, 0);
        }
        if (Input.GetMouseButton(0) && touchHeld && !isDragging)
        {
            if (Vector2.Distance(Input.mousePosition, touchStartPos) > dragThreshold)
            {
                isDragging = true;
            }
        }
        if (Input.GetMouseButtonUp(0) && touchHeld)
        {
            EndTouch(Input.mousePosition);
        }
    }
    #endregion

    #region ▶ 터치 입력 (모바일)
    private void HandleTouchInput()
    {
        if (Input.touchCount == 0) return;
        Touch t = Input.GetTouch(0);
        if (t.phase == TouchPhase.Began)
        {
            StartTouch(t.position, t.fingerId);
        }
        else if (t.fingerId == activeTouchId && touchHeld && !isDragging)
        {
            if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
            {
                if (Vector2.Distance(t.position, touchStartPos) > dragThreshold)
                {
                    isDragging = true;
                }
            }
            else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
            {
                EndTouch(t.position);
            }
        }
    }
    #endregion

    #region ▶ 터치/클릭 시작(StartTouch)
    private void StartTouch(Vector2 screenPos, int touchId)
    {
        touchHeld = true;
        activeTouchId = touchId;
        isDragging = false;
        touchStartPos = screenPos;
        touchStartTime = Time.time;

        Debug.Log($"[HouseTouchManager] StartTouch: screenPos={screenPos}, touchId={touchId}");

        // 1) 화면 좌표 → 월드 좌표
        Vector3 worldPoint = mainCamera.ScreenToWorldPoint(screenPos);
        worldPoint.z = 0f;
        Debug.Log($"[HouseTouchManager]  WorldPoint = {worldPoint}");

        // 2) Raycast로 HouseLayer에 속한 TilemapCollider2D 감지
        RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero, Mathf.Infinity, houseLayerMask);
        if (hit.collider == null)
        {
            Debug.Log("[HouseTouchManager]  Raycast hit NOTHING on HouseLayer.");
            return;
        }

        Debug.Log($"[HouseTouchManager]  Raycast hit collider: {hit.collider.name}");

        // 3) 히트된 Collider가 TilemapCollider2D인지 검사
        TilemapCollider2D hitCollider = hit.collider.GetComponent<TilemapCollider2D>();
        if (hitCollider == null)
        {
            Debug.Log("[HouseTouchManager]  Hit collider is NOT a TilemapCollider2D.");
            return;
        }
        Debug.Log($"[HouseTouchManager]  Hit Collider is TilemapCollider2D on {hitCollider.gameObject.name}");

        // 4) 이 TilemapCollider2D가 “House” 오브젝트(=this.transform)의 자식 계층인지 검사
        if (!hitCollider.transform.IsChildOf(this.transform))
        {
            Debug.Log("[HouseTouchManager]  Hit is NOT a child of this House.");
            return;
        }
        Debug.Log("[HouseTouchManager]  Hit is indeed under this House.");

        // 5) Screen→World→Cell 로 터치된 셀 좌표 계산
        Tilemap tilemap = hitCollider.GetComponent<Tilemap>();
        Vector3Int tappedCell = tilemap.WorldToCell(worldPoint);
        Debug.Log($"[HouseTouchManager]  tappedCell = {tappedCell}");

        // 6) 실제로 해당 셀에 타일이 있는지 검사
        bool hasTile = tilemap.HasTile(tappedCell);
        Debug.Log($"[HouseTouchManager]  tilemap.HasTile({tappedCell}) = {hasTile}");
        if (!hasTile) return;

        // 7) “House” 아래 모든 Tilemap에 대해
        //    “타일이 하나라도 깔려 있는 맵”만 하이라이트(전체 Tint) 처리
        Tilemap[] houseMaps = this.transform.GetComponentsInChildren<Tilemap>();
        Debug.Log($"[HouseTouchManager]  Found {houseMaps.Length} child Tilemaps under House.");

        highlightedMaps.Clear();
        int mapCount = 0;

        foreach (var map in houseMaps)
        {
            // ▶ “실제로 타일이 하나 이상 있는지” 체크
            var bounds = map.cellBounds;
            bool anyTile = false;
            foreach (var cellPos in bounds.allPositionsWithin)
            {
                if (map.HasTile(cellPos))
                {
                    anyTile = true;
                    break;
                }
            }
            if (!anyTile)
            {
                Debug.Log($"[HouseTouchManager]  {map.gameObject.name} has no tiles, skip.");
                continue;
            }

            // ▶ 원래 Tint 색 저장 후, 전체를 highlightColor로 Tint
            MapInfo info = new MapInfo
            {
                map = map,
                originalColor = map.color
            };
            map.color = highlightColor;

            highlightedMaps.Add(info);
            Debug.Log($"[HouseTouchManager]  {map.gameObject.name} tinted to {highlightColor}");
            mapCount++;
        }

        Debug.Log($"[HouseTouchManager]  Total highlighted Tilemaps = {mapCount}");
    }
    #endregion

    #region ▶ 터치/클릭 종료(EndTouch)
    private void EndTouch(Vector2 screenPos)
    {
        float heldTime = Time.time - touchStartTime;

        if (!isDragging && highlightedMaps.Count > 0 && heldTime <= maxTapTime)
        {
            // 짧은 탭이면 내부 진입
            OnHouseTapped();
        }

        // 하이라이트 복원
        CancelHighlight();
        touchHeld = false;
        isDragging = false;
        activeTouchId = -1;
    }
    #endregion

    #region ▶ 하이라이트 복원(CancelHighlight)
    private void CancelHighlight()
    {
        foreach (var info in highlightedMaps)
        {
            info.map.color = info.originalColor;
        }
        highlightedMaps.Clear();
    }
    #endregion

    #region ▶ 집 탭 시 로직(OnHouseTapped)
    private void OnHouseTapped()
    {
        Debug.Log($"House '{houseID}' tapped! Entering interior...");

        if (uiManager != null)
        {
            uiManager.EnterHouse(houseID);
        }
        else
        {
            Debug.LogWarning("[HouseTouchManager] uiManager가 할당되지 않았습니다!");
        }
    }
    #endregion
}
