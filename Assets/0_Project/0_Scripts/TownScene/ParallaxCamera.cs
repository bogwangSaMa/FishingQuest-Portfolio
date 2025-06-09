using UnityEngine;

[RequireComponent(typeof(Camera))]
public class ParallaxCamera : MonoBehaviour
{
    [Header("Camera Settings")]
    [Tooltip("Main Camera. 비워두면 Camera.main을 자동 참조")]
    public Camera cam;

    [Tooltip("줌 시 기준이 될 땅(ground)의 월드 Y 좌표 (예: 바닥 타일 높이가 0이면 0)")]
    public float groundY = 0f;

    [Tooltip("카메라의 최소 Orthographic Size (줌 인 한계)")]
    public float minOrthoSize = 3f;

    [Tooltip("카메라의 최대 Orthographic Size (줌 아웃 한계)")]
    public float maxOrthoSize = 10f;

    [Tooltip("마우스 휠(또는 터치) 줌 감도")]
    public float zoomSpeed = 2f;

    [Header("X-Axis Clamp (World X 좌표)")]
    [Tooltip("카메라가 왼쪽으로 이동할 수 있는 최소 X")]
    public float minX = -10f;
    [Tooltip("카메라가 오른쪽으로 이동할 수 있는 최대 X")]
    public float maxX = 10f;

    [Header("Inertia Settings")]
    [Tooltip("드래그를 놓은 뒤 관성 이동을 감쇠하는 속도. 클수록 빨리 멈춤.")]
    public float inertiaDamping = 5f;
    [Tooltip("관성 이동 속도를 0으로 간주할 최소 임계값")]
    public float inertiaThreshold = 0.05f;

    [System.Serializable]
    public class ParallaxLayer
    {
        [Tooltip("이 레이어로 사용할 Transform (예: Background, Midground 등)")]
        public Transform layerTransform;

        [Range(0f, 1f)]
        [Tooltip("카메라 이동 시 이 레이어가 움직이는 비율 (0 = 멀리, 1 = 카메라와 동일)")]
        public float moveFactor = 1f;

        [Tooltip("줌 시 이 레이어가 커지거나 작아지는 비율 (양수: 줌 인 시 커짐, 음수: 줌 인 시 작아짐)")]
        public float zoomFactor = 1f;
    }

    [Header("Parallax Layers")]
    [Tooltip("인스펙터에서 순서대로 Background→Midground→Foreground 등을 Drag & Drop")]
    public ParallaxLayer[] layers;

    // 내부 상태 변수
    private bool isDragging = false;            // 드래그 중인지
    private int activePointerId = -1;           // 터치 id (마우스는 -1)
    private Vector2 lastPointerPos = Vector2.zero; // 마지막 포인터 위치
    private float cameraVelocity = 0f;          // 관성 속도 (X축)

    private Vector3 prevCamPos;      // 이전 프레임 카메라 위치 (파랄랙스용)
    private float defaultOrthoSize;  // 초기 Orthographic Size (줌 기준)
    private float prevZoomRatio;     // 이전 프레임의 줌 배율

    void Awake()
    {
        if (cam == null) cam = Camera.main;

        defaultOrthoSize = cam.orthographicSize;
        prevCamPos = cam.transform.position;
        prevZoomRatio = 1f;
    }

    void Update()
    {
        HandleDragUnified();   // 드래그 처리 (마우스+터치 통합)
        HandleZoom();          // 줌 처리
        ApplyInertia();        // 관성 적용
    }

    void LateUpdate()
    {
        // 카메라 X 이동량 계산
        Vector3 currentCamPos = cam.transform.position;
        float deltaX = currentCamPos.x - prevCamPos.x;

        // 패럴랙스 X 이동 적용
        foreach (var layer in layers)
        {
            if (layer.layerTransform == null) continue;
            Vector3 lp = layer.layerTransform.localPosition;
            lp.x += deltaX * layer.moveFactor;
            layer.layerTransform.localPosition = lp;
        }

        // 줌 배율 계산
        float currZoomRatio = defaultOrthoSize / cam.orthographicSize;

        // 패럴랙스 줌 적용 (groundY pivot 기준)
        ApplyParallaxZoomWithGroundPivot(prevZoomRatio, currZoomRatio);

        // 상태 저장
        prevCamPos = currentCamPos;
        prevZoomRatio = currZoomRatio;
    }

    // 마우스 + 터치 통합 드래그
    private void HandleDragUnified()
    {
        // 드래그 시작
        if (Input.GetMouseButtonDown(0))
        {
            BeginDrag(Input.mousePosition, -1);
        }
        else if (Input.touchCount > 0 && activePointerId < 0)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Began)
                BeginDrag(t.position, t.fingerId);
        }

        // 드래그 중
        if (isDragging)
        {
            bool dragEnded = false;
            Vector2 currentPos = Vector2.zero;

            if (activePointerId == -1) // 마우스
            {
                if (Input.GetMouseButton(0))
                    currentPos = Input.mousePosition;
                else
                    dragEnded = true;
            }
            else // 터치
            {
                if (Input.touchCount == 0)
                    dragEnded = true;
                else
                {
                    Touch t = Input.GetTouch(0);
                    if (t.fingerId != activePointerId) return;
                    if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                        dragEnded = true;
                    else
                        currentPos = t.position;
                }
            }

            if (!dragEnded)
                MoveCameraByPointer(currentPos);
            else
            {
                // 드래그 종료 시 상태 초기화
                isDragging = false;
                activePointerId = -1;
            }
        }
    }

    private void BeginDrag(Vector2 screenPos, int pointerId)
    {
        isDragging = true;
        activePointerId = pointerId;
        cameraVelocity = 0f;
        lastPointerPos = screenPos;
    }

    private void MoveCameraByPointer(Vector2 screenPosNow)
    {
        Vector3 worldBefore = cam.ScreenToWorldPoint(new Vector3(lastPointerPos.x, lastPointerPos.y, cam.nearClipPlane));
        Vector3 worldAfter = cam.ScreenToWorldPoint(new Vector3(screenPosNow.x, screenPosNow.y, cam.nearClipPlane));
        Vector3 worldDelta = worldBefore - worldAfter;

        cam.transform.position += new Vector3(worldDelta.x, 0f, 0f);
        cameraVelocity = worldDelta.x / (Time.deltaTime > 0f ? Time.deltaTime : 0.02f);

        ClampCameraX();
        lastPointerPos = screenPosNow;
    }

    // 관성 적용
    private void ApplyInertia()
    {
        if (isDragging) return;

        if (Mathf.Abs(cameraVelocity) > inertiaThreshold)
        {
            cam.transform.position += new Vector3(cameraVelocity * Time.deltaTime, 0f, 0f);
            ClampCameraX();
            cameraVelocity = Mathf.Lerp(cameraVelocity, 0f, inertiaDamping * Time.deltaTime);
        }
        else
        {
            cameraVelocity = 0f;
        }
    }

    // 줌 처리 (groundY pivot 기준 + X clamp)
    private void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0f)
        {
            float oldOrtho = cam.orthographicSize;
            Vector3 camPos = cam.transform.position;

            float pivotNormY = (groundY - camPos.y) / (2f * oldOrtho);
            float targetOrtho = Mathf.Clamp(oldOrtho - scroll * zoomSpeed, minOrthoSize, maxOrthoSize);
            cam.orthographicSize = targetOrtho;

            float newCamY = groundY - pivotNormY * (2f * targetOrtho);
            cam.transform.position = new Vector3(camPos.x, newCamY, camPos.z);

            ClampCameraX();
        }
    }

    // 패럴랙스 줌 적용
    private void ApplyParallaxZoomWithGroundPivot(float oldZoomRatio, float newZoomRatio)
    {
        Vector3 pivot = new Vector3(cam.transform.position.x, groundY, cam.transform.position.z);
        foreach (var layer in layers)
        {
            if (layer.layerTransform == null) continue;
            Transform t = layer.layerTransform;

            float oldScale = 1f + (oldZoomRatio - 1f) * layer.zoomFactor;
            float newScale = 1f + (newZoomRatio - 1f) * layer.zoomFactor;

            Vector3 worldPos = t.position;
            Vector3 offset = worldPos - pivot;
            float scaleRatio = (oldScale != 0f) ? (newScale / oldScale) : 1f;
            Vector3 offsetScaled = offset * scaleRatio;
            Vector3 newWorldPos = pivot + offsetScaled;

            t.localScale = new Vector3(newScale, newScale, 1f);
            t.position = newWorldPos;
        }
    }

    // 카메라 X 좌표 Clamp
    private void ClampCameraX()
    {
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        float clampMin = minX + halfWidth;
        float clampMax = maxX - halfWidth;

        float clampedX = Mathf.Clamp(cam.transform.position.x, clampMin, clampMax);
        Vector3 p = cam.transform.position;
        cam.transform.position = new Vector3(clampedX, p.y, p.z);
    }
}
