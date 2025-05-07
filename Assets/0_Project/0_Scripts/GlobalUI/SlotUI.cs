using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 슬롯 프리팹에 붙여서, 아이템 아이콘과 개수를 설정합니다.
/// </summary>
public class SlotUI : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("아이템 아이콘을 표시할 Image 컴포넌트")]
    [SerializeField] private Image iconImg;
    [Tooltip("아이템 개수를 표시할 Text 컴포넌트")]
    [SerializeField] private TMP_Text countText;

    /// <summary>
    /// 슬롯을 아이템 정보로 초기화합니다.
    /// </summary>
    /// <param name="so">ItemSO 데이터</param>
    /// <param name="count">현재 슬롯 내 아이템 개수</param>
    public void Setup(ItemSO so, int count)
    {
        if (so == null || iconImg == null || countText == null)
            return;

        // 아이콘 설정
        iconImg.sprite = so.icon;

        // 최대 스택이 1보다 크면 개수 표시, 아니면 빈 문자열
        countText.text = so.maxStack > 1 ? count.ToString() : "";
    }
}
