using UnityEngine;

/// <summary>
/// Bait.prefab 루트에 붙여,
/// 자식으로 붙어 있는 UI(PatternUI, FishStatusUI 등)를 제어하는 전담 컴포넌트.
/// FishingCycleManager나 PatternExecutor가 이 컴포넌트를 통해 UI를 토글합니다.
/// </summary>
public class BaitUIController : MonoBehaviour
{
    [Header("Pattern Icon UI")]
    [Tooltip("미끼 위에 떠 있는 패턴 아이콘 UI prefab의 PatternIconUIController")]
    [SerializeField] private PatternIconUIController patternUI;

    /// <summary>패턴 UI 보이기</summary>
    public void ShowPatternUI()
    {
        if (patternUI != null) patternUI.Show();
    }

    /// <summary>패턴 UI 숨기기</summary>
    public void HidePatternUI()
    {
        if (patternUI != null) patternUI.Hide();
    }

    /// <summary>패턴 아이콘 교체</summary>
    public void SetPatternIcon(Sprite sprite)
    {
        if (patternUI != null) patternUI.SetIcon(sprite);
    }
}
