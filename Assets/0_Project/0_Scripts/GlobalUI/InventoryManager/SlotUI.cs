using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class SlotUI : MonoBehaviour, IPointerClickHandler
{
    [Header("UI References")]
    [Tooltip("아이템 아이콘을 표시할 Image 컴포넌트")]
    [SerializeField] private Image iconImg;
    [Tooltip("아이템 개수를 표시할 Text 컴포넌트")]
    [SerializeField] private TMP_Text countText;


    [SerializeField] private Image backgroundImg; // 레어도별 배경 이미지
    [SerializeField] private Sprite commonBG;
    [SerializeField] private Sprite uncommonBG;
    [SerializeField] private Sprite rareBG;
    [SerializeField] private Sprite epicBG;
    [SerializeField] private Sprite legendaryBG;


    // 추가: 현재 이 UI가 참조하고 있는 InventorySlot
    private InventorySlot currentSlot;

    // 기존 필드들: SO 기반 Setup을 위해 남겨둡니다
    private ItemSO currentSO;
    private int currentCount;

    /// <summary>
    /// 인벤토리 슬롯 객체로 초기화합니다.
    /// </summary>
    internal void Setup(InventorySlot invSlot)
    {
        // ① 현재 슬롯 저장
        currentSlot = invSlot;

        // ② 슬롯의 itemId로 SO 로드
        if (!InventoryManager.Instance.TryGetItemSO(invSlot.itemId, out var so))
        {
            iconImg.sprite = null;
            countText.text = "";
            return;
        }

        // ③ UI 세팅
        currentSO = so;
        currentCount = invSlot.count;
        iconImg.sprite = so.icon;
        countText.text = so.maxStack > 1 ? invSlot.count.ToString() : "";

        // ③ UI 세팅
        currentSO = so;
        currentCount = invSlot.count;
        iconImg.sprite = so.icon;
        countText.text = so.maxStack > 1 ? invSlot.count.ToString() : "";

        // ④ 레어도 배경 처리 (장비 아이템만)
        if (so.category == ItemCategory.Equipment)
        {
            if (so is EquipmentSO equipSO)
            {
                switch (equipSO.rarity)
                {
                    case Rarity.Common: backgroundImg.sprite = commonBG; break;
                    case Rarity.Uncommon: backgroundImg.sprite = uncommonBG; break;
                    case Rarity.Rare: backgroundImg.sprite = rareBG; break;
                    case Rarity.Epic: backgroundImg.sprite = epicBG; break;
                    case Rarity.Legendary: backgroundImg.sprite = legendaryBG; break;
                }
            }
        }
        else
        {
            backgroundImg.sprite = commonBG; // 기본값 또는 비활성화
        }

    }

    /// <summary>
    /// (기존) SO와 count로 초기화합니다.
    /// </summary>
    public void Setup(ItemSO so, int count)
    {
        // SO 기반 세팅일 땐 currentSlot을 null로
        currentSlot = null;

        currentSO = so;
        currentCount = count;
        iconImg.sprite = so.icon;
        countText.text = so.maxStack > 1 ? count.ToString() : "";
    }

    /// <summary>
    /// 슬롯 클릭 시 호출됩니다.
    /// </summary>
    public void OnPointerClick(PointerEventData eventData)
    {
        if (currentSlot != null)
        {
            // InventorySlot 기반으로 툴팁 띄우기
            InventoryTooltip.Instance.Show(currentSlot);
        }
    }
}
