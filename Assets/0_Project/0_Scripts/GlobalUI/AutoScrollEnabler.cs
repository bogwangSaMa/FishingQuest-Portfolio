using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
public class AutoScrollEnabler : MonoBehaviour
{
    private ScrollRect scrollRect;
    private RectTransform contentRT;
    private RectTransform viewportRT;

    void Awake()
    {
        scrollRect = GetComponent<ScrollRect>();
        contentRT = scrollRect.content;
        viewportRT = scrollRect.viewport ?? (RectTransform)scrollRect.transform;
    }

    void Start()
    {
        UpdateScrollState();
    }

    /// <summary>
    /// 콘텐츠나 레이아웃이 바뀔 때 호출하세요.
    /// </summary>
    public void UpdateScrollState()
    {
        // 레이아웃이 반영된 후에 계산할 수 있도록 강제 레이아웃 빌드
        LayoutRebuilder.ForceRebuildLayoutImmediate(contentRT);

        // 수직 스크롤 여부
        bool needVertical = contentRT.rect.height > viewportRT.rect.height;
        scrollRect.vertical = needVertical;

        // 수평 스크롤 여부 (필요하다면)
        bool needHorizontal = contentRT.rect.width > viewportRT.rect.width;
        scrollRect.horizontal = needHorizontal;
    }
}
