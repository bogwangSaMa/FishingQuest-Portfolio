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
    private Vector3 prevCamPos;      // 이전 프레임 카메라 위치 (파랄랙스용)
    private float defaultOrthoSize;  // 초기 Orthographic Size (줌 기준)
    private float prevZoomRatio;     // 이전 프레임의 (defaultOrthoSize / oldOrthoSize)

    private bool isDragging = false; // 드래그 중인지
    private Vector2 lastMousePosition; // 드래그 중 마지막 입력 위치

    private float cameraVelocity = 0f; // 관성(inertia) 속도 (X축)

    void Awake()
    {
        if (cam == null) cam = Camera.main;

        defaultOrthoSize = cam.orthographicSize;
        prevCamPos = cam.transform.position;
        prevZoomRatio = 1f;
    }

    void Update()
    {
        // 1) 드래그 처리 (마우스/터치 공통)
        HandleDrag();

        // 2) 줌 처리 (마우스 휠 혹은 터치 확대/축소)
        HandleZoom();

        // 3) 드래그가 끝난 뒤 남은 관성 이동
        if (!isDragging && Mathf.Abs(cameraVelocity) > inertiaThreshold)
        {
            float deltaX = cameraVelocity * Time.deltaTime;
            cam.transform.position += new Vector3(deltaX, 0f, 0f);

            // 관성 감쇠
            cameraVelocity = Mathf.Lerp(cameraVelocity, 0f, inertiaDamping * Time.deltaTime);

            ClampCameraX();
        }
        else if (!isDragging)
        {
            cameraVelocity = 0f;
        }
    }

    void LateUpdate()
    {
        // (A) 카메라 X 이동량 계산 (드래그 + 관성 반영)
        Vector3 currentCamPos = cam.transform.position;
        float deltaX = currentCamPos.x - prevCamPos.x;

        // (B) 패럴랙스 적용 (각 레이어별로 moveFactor 곱해서 이동)
        foreach (var layer in layers)
        {
            if (layer.layerTransform == null) continue;
            Vector3 lp = layer.layerTransform.localPosition;
            lp.x += deltaX * layer.moveFactor;
            layer.layerTransform.localPosition = lp;
        }

        // (C) 줌 배율 계산 (defaultOrthoSize / 현재 orthoSize)
        float currZoomRatio = defaultOrthoSize / cam.orthographicSize;

        // (D) 패럴랙스 줌 (groundY pivot 기준으로 스케일·위치 보정)
        ApplyParallaxZoomWithGroundPivot(prevZoomRatio, currZoomRatio);

        // (E) 상태 저장
        prevCamPos = currentCamPos;
        prevZoomRatio = currZoomRatio;
    }

    #region ▶ 드래그 처리 (마우스/터치 공통)
    private void HandleDrag()
    {
        // 마우스 왼쪽 버튼 혹은 터치 하나만 처리
#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            isDragging = true;
            lastMousePosition = Input.mousePosition;
        }
        else if (Input.GetMouseButton(0) && isDragging)
        {
            DragCamera(Input.mousePosition);
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }
#else
        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Began)
            {
                isDragging = true;
                lastMousePosition = t.position;
            }
            else if ((t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary) && isDragging)
            {
                DragCamera(t.position);
            }
            else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
            {
                isDragging = false;
            }
        }
#endif
    }

    private void DragCamera(Vector2 currentScreenPos)
    {
        // 스크린 좌표 → 월드 좌표 변환
        Vector3 worldBefore = cam.ScreenToWorldPoint(new Vector3(
            lastMousePosition.x,
            lastMousePosition.y,
            cam.nearClipPlane));
        Vector3 worldAfter = cam.ScreenToWorldPoint(new Vector3(
            currentScreenPos.x,
            currentScreenPos.y,
            cam.nearClipPlane));

        Vector3 worldDelta = worldBefore - worldAfter;

        // x축 이동만
        cam.transform.position += new Vector3(worldDelta.x, 0f, 0f);

        // 관성 속도 업데이트
        cameraVelocity = worldDelta.x / Time.deltaTime;

        // 이동 시 경계 제한
        ClampCameraX();

        // ★ 이전(prev) 카메라 위치를 여기서 갱신하지 않습니다!  
        //    // prevCamPos = cam.transform.position;  <- 이 코드를 제거하세요.

        // 마지막 드래그 위치 저장
        lastMousePosition = currentScreenPos;
    }

    #endregion

    #region ▶ 줌 처리 (groundY Pivot + X Clamp)
    private void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0f)
        {
            float oldOrtho = cam.orthographicSize;
            Vector3 camPos = cam.transform.position;

            float pivotNormY = (groundY - camPos.y) / (2f * oldOrtho);
            float targetOrtho = oldOrtho - scroll * zoomSpeed;
            targetOrtho = Mathf.Clamp(targetOrtho, minOrthoSize, maxOrthoSize);
            cam.orthographicSize = targetOrtho;

            float newCamY = groundY - pivotNormY * (2f * targetOrtho);
            cam.transform.position = new Vector3(camPos.x, newCamY, camPos.z);

            ClampCameraX();
        }
    }
    #endregion

    #region ▶ 패럴랙스 줌 (groundY Pivot 기준 스케일·위치 보정)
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
    #endregion

    #region ▶ 카메라 X 좌표 Clamp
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
    #endregion
}
