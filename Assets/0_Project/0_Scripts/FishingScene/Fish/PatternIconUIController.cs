using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 물고기 패턴에 따라 위에 떠 있는 아이콘을 변경·토글하는 컨트롤러
/// </summary>
public class PatternIconUIController : MonoBehaviour
{
    [SerializeField] private GameObject root;    // 이 빈 오브젝트(전체 토글용)
    [SerializeField] private Image iconImage;     // 아이콘 표시용 Image

    private void Awake()
    {
        root.SetActive(false);
    }

    /// <summary>
    /// UI 전체 보이기
    /// </summary>
    public void Show()
    {
        root.SetActive(true);
    }

    /// <summary>
    /// UI 전체 숨기기
    /// </summary>
    public void Hide()
    {
        root.SetActive(false);
    }

    /// <summary>
    /// 아이콘 스프라이트만 교체해서 표시
    /// </summary>
    public void SetIcon(Sprite sprite)
    {
        iconImage.sprite = sprite;
    }
}
