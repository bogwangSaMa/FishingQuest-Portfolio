using UnityEngine;

[RequireComponent(typeof(Camera))]
public class LetterboxAspectEnforcer : MonoBehaviour
{
    [Tooltip("최소 허용 가로:세로 비율")]
    public float minAspect = 2f;   // 2 : 1

    Camera cam;
    int lastW, lastH;

    void Awake()
    {
        cam = GetComponent<Camera>();
        Apply();
    }

    void Update()
    {
        if (Screen.width != lastW || Screen.height != lastH)
            Apply();
    }

    void Apply()
    {
        lastW = Screen.width;
        lastH = Screen.height;

        float windowAspect = (float)Screen.width / Screen.height;

        if (windowAspect < minAspect)        // 16:10, 4:3 등
        {
            float scaleHeight = windowAspect / minAspect; // 0~1
            cam.rect = new Rect
            (
                0f,
                (1f - scaleHeight) * 0.5f,  // 위·아래 여백
                1f,
                scaleHeight
            );
        }
        else                                 // 2:1 이상(3:1, 4:1 …)
        {
            cam.rect = new Rect(0, 0, 1, 1); // 전체 화면 사용 (좌·우 레터박스 없음)
        }
    }
}
