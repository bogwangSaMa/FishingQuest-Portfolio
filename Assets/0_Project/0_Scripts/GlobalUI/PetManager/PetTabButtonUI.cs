using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class PetTabButtonUI : MonoBehaviour
{
    public FilterCategory category;    // 이 버튼이 담당하는 필터
    public Image targetImage;          // Image 컴포넌트 참조
    public Sprite normalSprite;        // 비선택 상태 스프라이트
    public Sprite selectedSprite;      // 선택 상태 스프라이트

    private Button _btn;
    private PetManagerUI _manager;

    void Awake()
    {
        _btn = GetComponent<Button>();
        // 부모 매니저를 찾아두면 편합니다.
        _manager = GetComponentInParent<PetManagerUI>();
        _btn.onClick.AddListener(OnClicked);
    }

    private void OnClicked()
    {
        _manager.SelectTab(category);
    }

    /// <summary>
    /// 매니저에서 탭 전환 시 호출되어 비주얼만 변경
    /// </summary>
    public void SetSelected(bool selected)
    {
        targetImage.sprite = selected ? selectedSprite : normalSprite;
    }
}

public enum FilterCategory
{
    All,
    Warrior,
    Rogue,
    Mage,
    Priest,
    Hunter,
    Spirit
}
