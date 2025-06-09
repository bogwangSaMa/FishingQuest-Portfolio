using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 화면 비율이 minAspect(예: 2:1)보다 좁아지면
/// CanvasScaler의 matchWidthOrHeight를 Width(0)로 바꿔
/// UI를 가로 기준으로 축소한다.
/// 가로가 넓으면 Height(1)로 되돌린다.
/// </summary>
[RequireComponent(typeof(CanvasScaler))]
public class AdaptiveUIScaler : MonoBehaviour
{
    [Tooltip("세로가 이 값보다 커질 때 UI를 축소한다 (가로:세로)")]
    public float minAspect = 2f;        // 2 : 1

    CanvasScaler scaler;
    int prevW, prevH;

    void Awake()
    {
        scaler = GetComponent<CanvasScaler>();
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        Apply();
    }

    void Update()
    {
        if (Screen.width != prevW || Screen.height != prevH)
            Apply();
    }

    void Apply()
    {
        prevW = Screen.width;
        prevH = Screen.height;

        float aspect = (float)Screen.width / Screen.height;

        // ① 2:1 미만 → Width(0) 기준으로 축소
        // ② 2:1 이상 → Height(1) 기준으로 원래 크기
        scaler.matchWidthOrHeight = (aspect < minAspect) ? 0f : 1f;
    }
}
