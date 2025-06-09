using UnityEngine;

/// <summary>
/// 아무것도 렌더하지 않고, 매 프레임 화면 전체를 검정색으로만 지우는 전용 카메라.
/// (Letterbox 전용 ‘청소부’)
/// </summary>
[RequireComponent(typeof(Camera))]
public class LetterboxClearCamera : MonoBehaviour
{
    void Awake()
    {
        Camera cam = GetComponent<Camera>();

        cam.clearFlags = CameraClearFlags.SolidColor; // 단색으로 클리어
        cam.backgroundColor = Color.black;                 // 검정
        cam.cullingMask = 0;                           // 렌더 대상 없음
        cam.depth = -100;                        // 가장 먼저 실행
        cam.rect = new Rect(0, 0, 1, 1);        // 전체 화면
    }
}
