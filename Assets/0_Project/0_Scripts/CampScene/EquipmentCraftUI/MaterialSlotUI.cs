using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MaterialSlotUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text countText;

    /// <summary>
    /// materialIcon: OthersSO.icon  
    /// owned: 현재 보유 수량  
    /// required: 필요 수량  
    /// </summary>
    public void Setup(Sprite materialIcon, int owned, int required)
    {
        iconImage.sprite = materialIcon;
        countText.text = $"{owned}/{required}";
        // 보유량이 부족하면 색을 붉게 바꿀 수도 있습니다.
        if (owned < required)
            countText.color = Color.red;
        else
            countText.color = Color.white;
    }
}
