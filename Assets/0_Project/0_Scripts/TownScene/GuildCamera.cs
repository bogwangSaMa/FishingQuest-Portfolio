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

    // 외부맵에서 쓰던 줌 값 백업
    private float _prevOrthoSize;

    // 통합 입력 처리용 내부 상태
    private bool isDragging = false;
    private int activePointerId = -1;       // 터치 id, 마우스는 -1
    private Vector2 lastPointerPos;
    private float cameraVelocity = 0f;

    void Awake()
    {
        if (cam == null) cam = Camera.main;
        if (!cam.orthographic) cam.orthographic = true;
    }

    void OnEnable()
    {
        if (cam == null) cam = Camera.main;

        // 외부 줌 값 저장 후 내부 고정 줌 적용
        _prevOrthoSize = cam.orthographicSize;
        cam.orthographicSize = fixedOrthoSize;

        // 시작 위치 초기화
        Vector3 pos = cam.transform.position;
        cam.transform.position = new Vector3(initialPosition.x, initialPosition.y, pos.z);
        cameraVelocity = 0f;

        ClampCameraX();
    }

    void OnDisable()
    {
        // 원래 줌 복원
        if (cam != null)
            cam.orthographicSize = _prevOrthoSize;
    }

    void Update()
    {
        HandleDragUnified();
        ApplyInertia();
    }

    // 마우스 + 터치 통합 드래그
    private void HandleDragUnified()
    {
        // UI 요소 위에서의 입력은 무시
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        // 입력 시작
        if (Input.GetMouseButtonDown(0))
        {
            BeginDrag(Input.mousePosition, -1);
        }
        else if (Input.touchCount > 0 && activePointerId < 0)
        {
            Touch t0 = Input.GetTouch(0);
            // UI 위 터치는 무시
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(t0.fingerId))
                return;

            if (t0.phase == TouchPhase.Began)
                BeginDrag(t0.position, t0.fingerId);
        }

        // 드래그 진행 또는 종료
        if (isDragging)
        {
            bool dragEnded = false;
            Vector2 currentPos = Vector2.zero;

            if (activePointerId == -1)
            {
                // 마우스 드래그
                if (Input.GetMouseButton(0))
                    currentPos = Input.mousePosition;
                else
                    dragEnded = true;
            }
            else
            {
                // 터치 드래그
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
                MoveCamera(currentPos);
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

    private void MoveCamera(Vector2 screenNow)
    {
        // 스크린 좌표 → 월드 좌표 변환
        Vector3 worldOld = cam.ScreenToWorldPoint(new Vector3(lastPointerPos.x, lastPointerPos.y, cam.nearClipPlane));
        Vector3 worldNew = cam.ScreenToWorldPoint(new Vector3(screenNow.x, screenNow.y, cam.nearClipPlane));
        Vector3 delta = worldOld - worldNew;

        // X축 이동
        cam.transform.position += new Vector3(delta.x, 0f, 0f);
        float dt = Time.deltaTime > 0f ? Time.deltaTime : 0.02f;
        cameraVelocity = delta.x / dt;

        ClampCameraX();
        lastPointerPos = screenNow;
    }

    // 드래그 해제 후 관성 적용
    private void ApplyInertia()
    {
        if (isDragging) return;

        if (Mathf.Abs(cameraVelocity) > inertiaThreshold)
        {
            float deltaX = cameraVelocity * Time.deltaTime;
            cam.transform.position += new Vector3(deltaX, 0f, 0f);
            ClampCameraX();
            cameraVelocity = Mathf.Lerp(cameraVelocity, 0f, inertiaDamping * Time.deltaTime);
        }
        else
        {
            cameraVelocity = 0f;
        }
    }

    // 카메라 X 좌표 Clamp
    private void ClampCameraX()
    {
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;
        float minClamp = minX + halfW;
        float maxClamp = maxX - halfW;
        Vector3 pos = cam.transform.position;
        pos.x = Mathf.Clamp(pos.x, minClamp, maxClamp);
        cam.transform.position = pos;
    }
}
