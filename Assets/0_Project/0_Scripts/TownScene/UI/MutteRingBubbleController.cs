using UnityEngine;
using TMPro;

public class MutteRingBubbleController : MonoBehaviour
{
    [SerializeField] TMP_Text _text;
    RectTransform _rt;
    Transform _target;
    Camera _cam;
    Vector3 _worldOffset;
    RectTransform _canvasRect;

    public void Initialize(Transform target, Camera cam, Vector3 worldOffset)
    {
        _target = target;
        _cam = cam;
        _worldOffset = worldOffset;
        _rt = GetComponent<RectTransform>();

        // 부모가 Canvas라면 이렇게 가져올 수 있습니다.
        _canvasRect = _rt.parent as RectTransform;
    }

    void LateUpdate()
    {
        if (_target == null || _cam == null || _canvasRect == null) return;

        // 1) 월드 → 화면 픽셀 좌표
        Vector3 screenPos = _cam.WorldToScreenPoint(_target.position + _worldOffset);

        // 2) 화면 픽셀 → 캔버스 월드 좌표
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                _canvasRect,
                screenPos,
                _cam,          // Screen Space - Camera 모드일 때는 카메라 참조
                out Vector3 worldPos))
        {
            _rt.position = worldPos;
        }
    }

    public void Show(string message)
    {
        _text.text = message;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
