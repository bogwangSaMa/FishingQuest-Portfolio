using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    public static TabController Instance { get; private set; }

    [Header("탭 버튼들")]
    [SerializeField] private Button[] tabs;
    [SerializeField] private RectTransform[] tabRects;

    [Header("크기 설정")]
    [SerializeField] private float normalWidth = 50f;
    [SerializeField] private float selectedWidth = 70f;

    // 탭 순서와 ItemCategory 열거형이 일치해야 합니다.
    // 0: Equipment, 1: Rune, 2: Consumable, 3: Others
    public ItemCategory currentCategory { get; private set; } = ItemCategory.Equipment;
    private int currentIndex = 0;

    void Awake()
    {
        // 싱글톤 초기화
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // 버튼에 클릭 이벤트 연결
        for (int i = 0; i < tabs.Length; i++)
        {
            int idx = i;
            tabs[i].onClick.AddListener(() => OnTabSelected(idx));
        }
        UpdateTabVisuals();
    }

    /// <summary>
    /// 탭 선택 시 호출: 카테고리 변경, 비주얼 & 인벤토리 갱신
    /// </summary>
    public void OnTabSelected(int index)
    {
        if (index == currentIndex) return;

        currentIndex = index;
        currentCategory = (ItemCategory)index;
        UpdateTabVisuals();

        // 실제 슬롯 목록 갱신
        InventoryUIController.Instance.RefreshUI();
    }

    /// <summary>
    /// 탭들의 RectTransform 크기를 조정해
    /// 선택된 탭만 크게 보이도록 함
    /// </summary>
    private void UpdateTabVisuals()
    {
        for (int i = 0; i < tabRects.Length; i++)
        {
            float w = (i == currentIndex) ? selectedWidth : normalWidth;
            tabRects[i].SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, w);
        }
    }

    /// <summary>
    /// 항상 장비(인덱스 0) 탭으로 되돌리고, 비주얼과 UI를 갱신합니다.
    /// </summary>
    public void ResetToEquipmentTab()
    {
        // 0이 이미 currentIndex라면 Update만 호출해주고,
        // 아니면 OnTabSelected(0)를 호출해줍니다.
        if (currentCategory == ItemCategory.Equipment)
        {
            UpdateTabVisuals();
            InventoryUIController.Instance.RefreshUI();
        }
        else
        {
            OnTabSelected(0);
        }
    }
}
