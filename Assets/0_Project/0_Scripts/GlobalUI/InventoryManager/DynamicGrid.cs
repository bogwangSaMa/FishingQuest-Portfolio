using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// DynamicGrid는 GridLayoutGroup이 적용된 Content 영역의 가로 크기를 기준으로
/// 지정된 열(columnCount) 개수만큼 슬롯(cell)이 고르게 배치되도록 자동으로 Cell Size를 조정합니다.
/// </summary>
[RequireComponent(typeof(GridLayoutGroup))]
public class DynamicGrid : MonoBehaviour
{
    [Header("한 줄에 배치할 슬롯(셀) 개수")]
    [Tooltip("한 줄에 표시할 슬롯 개수를 설정합니다.")]
    public int columnCount = 5;

    private GridLayoutGroup grid;
    private RectTransform rect;

    /// <summary>
    /// Awake 시 GridLayoutGroup과 RectTransform 컴포넌트를 가져와 초기화합니다.
    /// </summary>
    void Awake()
    {
        grid = GetComponent<GridLayoutGroup>();
        if (grid == null)
            Debug.LogError("DynamicGrid: GridLayoutGroup 컴포넌트를 찾을 수 없습니다.");

        rect = GetComponent<RectTransform>();
        if (rect == null)
            Debug.LogError("DynamicGrid: RectTransform 컴포넌트를 찾을 수 없습니다.");

        // 초기 셀 크기 조절
        AdjustCellSize();
    }

    /// <summary>
    /// RectTransform 크기가 변경될 때마다 호출되어 셀 크기를 재조정합니다.
    /// 패널 활성/비활성이나 화면 크기 변경 등에 대응합니다.
    /// </summary>
    void OnRectTransformDimensionsChange()
    {
        AdjustCellSize();
    }

    /// <summary>
    /// 전체 가로 폭에서 패딩과 간격을 제외한 영역을 columnCount로 나눠 셀 크기를 계산
    /// </summary>
    private void AdjustCellSize()
    {
        // 컴포넌트가 유효하지 않으면 동작하지 않음
        if (grid == null || rect == null)
            return;

        if (columnCount <= 0)
        {
            Debug.LogWarning("DynamicGrid: columnCount가 1 이상이어야 합니다.");
            return;
        }

        // 전체 가로 폭 계산
        float totalWidth = rect.rect.width
                         - grid.padding.left
                         - grid.padding.right
                         - grid.spacing.x * (columnCount - 1);

        // 각 셀의 한 변 크기 계산
        float cellSize = totalWidth / columnCount;

        // 셀 크기가 음수 또는 NaN일 경우 무시
        if (cellSize > 0 && !float.IsNaN(cellSize))
        {
            grid.cellSize = new Vector2(cellSize, cellSize);
        }
    }
}
