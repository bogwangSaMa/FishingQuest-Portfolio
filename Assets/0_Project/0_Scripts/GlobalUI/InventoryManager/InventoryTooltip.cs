using UnityEngine;
using UnityEngine.UI;

public class InventoryTooltip : MonoBehaviour
{
    public static InventoryTooltip Instance { get; private set; }

    [Header("UI 참조")]
    [SerializeField] private GameObject overlay;        // TooltipOverlay
    [SerializeField] private RectTransform tooltipPanel;  // TooltipPanel RectTransform
    [SerializeField] private GameObject contentSingle;  // ContentSingle 오브젝트
    [SerializeField] private GameObject itemInfoPrefab; // ItemInfoPanel.prefab

    private float hiddenY;
    private float visibleY = 0;

    void Awake()
    {
        // 싱글톤 초기화
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // 툴팁 초기 숨김 설정
        hiddenY = -tooltipPanel.rect.height;
        tooltipPanel.anchoredPosition = new Vector2(0, hiddenY);
        overlay.SetActive(false);
    }

    /// <summary>
    /// so: 클릭된 아이템 SO
    /// count: 해당 슬롯의 현재 개수
    /// </summary>
    public void Show(InventorySlot slot)
    {
        overlay.SetActive(true);

        // 기존 내용 지우기
        contentSingle.SetActive(true);
        foreach (Transform t in contentSingle.transform)
            Destroy(t.gameObject);

        // 프리팹 생성 & 세팅
        var go = Instantiate(itemInfoPrefab, contentSingle.transform);
        go.GetComponent<ItemInfoPanel>().Setup(slot);

        // 즉시 패널 올리기
        tooltipPanel.anchoredPosition = new Vector2(0, visibleY);


    }

    /// <summary>툴팁 닫기</summary>
    public void Hide()
    {
        tooltipPanel.anchoredPosition = new Vector2(0, hiddenY);
        overlay.SetActive(false);
    }
}
