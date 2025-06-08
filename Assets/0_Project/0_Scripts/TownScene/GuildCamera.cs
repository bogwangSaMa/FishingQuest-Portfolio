using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Camera))]
public class GuildCamera : MonoBehaviour
{
    [Header("Camera Settings")]
    [Tooltip("메인 카메라 (비워두면 자동 참조)")]
    public Camera cam;

    [Header("X-Axis Clamp (World X 좌표)")]
    [Tooltip("카메라가 이동할 수 있는 최소 X (월드 좌표)")]
    public float minX = -10f;
    [Tooltip("카메라가 이동할 수 있는 최대 X (월드 좌표)")]
    public float maxX = 10f;

    [Header("Inertia Settings (ParallaxCamera와 동일 방식)")]
    [Tooltip("드래그를 놓은 뒤 관성 이동을 감쇠하는 속도. 클수록 빨리 멈춤.")]
    public float inertiaDamping = 5f;
    [Tooltip("관성 이동 속도를 0으로 간주할 최소 임계값")]
    public float inertiaThreshold = 0.05f;

    [Header("초기 카메라 시작 위치 (월드 좌표)")]
    [Tooltip("길드 내부로 들어올 때 카메라가 항상 이 좌표에서 시작")]
    public Vector2 initialPosition = Vector2.zero;

    [Header("Zoom Settings")]
    [Tooltip("길드 내부로 들어올 때 적용할 고정 줌(Orthographic Size)")]
    public float fixedOrthoSize = 8.75f;

    private float _prevOrthoSize;   // 외부맵에서 쓰던 줌 값 백업

    private bool isDragging = false;
    private Vector2 lastMousePosition;
    private float cameraVelocity = 0f; // 관성 속도 (X축)

    void Awake()
    {
        if (cam == null) cam = Camera.main;

        if (_IsNotOrthographic())
        {
            cam.orthographic = true;
        }
    }

    void OnEnable()
    {
        if (cam == null) cam = Camera.main;

        // 외부에서 쓰던 줌 값을 저장 후
        _prevOrthoSize = cam.orthographicSize;
        // 내부 고정 줌으로 덮어씌움
        cam.orthographicSize = fixedOrthoSize;

        // 위치 초기화(기존 코드)
        Vector3 pos = cam.transform.position;
        cam.transform.position = new Vector3(initialPosition.x, initialPosition.y, pos.z);
        cameraVelocity = 0f;

        // 줌이 변했으므로 바로 Clamp
        ClampCameraX();
    }

    void OnDisable()
    {
        // 외부맵으로 돌아갈 때 원래 줌 복원
        if (cam != null)
            cam.orthographicSize = _prevOrthoSize;
    }

    void Update()
    {
        HandleDrag();
        ApplyInertia();
    }

    /// <summary>
    /// 마우스/터치 드래그로 카메라를 좌우로 이동시키며,
    /// 드래그 속도로 관성 속도를 업데이트
    /// </summary>
    private void HandleDrag()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

#if UNITY_EDITOR
            if (Input.GetMouseButtonDown(0))
        {
            isDragging = true;
            cameraVelocity = 0f;
            lastMousePosition = Input.mousePosition;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }

        if (Input.GetMouseButton(0) && isDragging)
        {
            Vector2 currentMousePos = Input.mousePosition;

            Vector3 worldOld = cam.ScreenToWorldPoint(new Vector3(
                lastMousePosition.x,
                lastMousePosition.y,
                cam.nearClipPlane));
            Vector3 worldNew = cam.ScreenToWorldPoint(new Vector3(
                currentMousePos.x,
                currentMousePos.y,
                cam.nearClipPlane));
            Vector3 worldDelta = worldOld - worldNew;

            // X축으로만 이동
            cam.transform.position += new Vector3(worldDelta.x, 0f, 0f);

            // 관성 속도 계산 (월드 단위 속도)
            float deltaTime = Time.deltaTime > 0f ? Time.deltaTime : 0.02f;
            cameraVelocity = worldDelta.x / deltaTime;

            ClampCameraX();

            lastMousePosition = currentMousePos;
        }
#else
        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(t.fingerId))
                return;

            if (t.phase == TouchPhase.Began)
            {
                isDragging = true;
                cameraVelocity = 0f;
                lastMousePosition = t.position;
            }
            else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
            {
                isDragging = false;
            }
            else if ((t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary) && isDragging)
            {
                Vector2 currentTouchPos = t.position;

                Vector3 worldOld = cam.ScreenToWorldPoint(new Vector3(
                    lastMousePosition.x,
                    lastMousePosition.y,
                    cam.nearClipPlane));
                Vector3 worldNew = cam.ScreenToWorldPoint(new Vector3(
                    currentTouchPos.x,
                    currentTouchPos.y,
                    cam.nearClipPlane));
                Vector3 worldDelta = worldOld - worldNew;

                cam.transform.position += new Vector3(worldDelta.x, 0f, 0f);

                float deltaTime = Time.deltaTime > 0f ? Time.deltaTime : 0.02f;
                cameraVelocity = worldDelta.x / deltaTime;

                ClampCameraX();

                lastMousePosition = currentTouchPos;
            }
        }
#endif
    }

    /// <summary>
    /// 드래그가 종료된 뒤 관성을 적용하여 카메라가 부드럽게 멈추도록 합니다.
    /// ParallaxCamera와 동일한 로직
    /// </summary>
    private void ApplyInertia()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (isDragging) return;

        if (Mathf.Abs(cameraVelocity) > inertiaThreshold)
        {
            float deltaX = cameraVelocity * Time.deltaTime;
            cam.transform.position += new Vector3(deltaX, 0f, 0f);

            ClampCameraX();

            // 관성 감쇠 (Lerp 사용)
            cameraVelocity = Mathf.Lerp(cameraVelocity, 0f, inertiaDamping * Time.deltaTime);
        }
        else
        {
            cameraVelocity = 0f;
        }
    }

    /// <summary>
    /// 카메라 X 위치를 minX~maxX 범위로 고정합니다.
    /// </summary>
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

    private bool _IsNotOrthographic()
    {
        return !cam.orthographic;
    }
}
