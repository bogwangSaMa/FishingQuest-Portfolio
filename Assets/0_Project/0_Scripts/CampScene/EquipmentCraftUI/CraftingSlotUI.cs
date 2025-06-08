using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CraftingSlotUI : MonoBehaviour
{
    [Header("UI 컴포넌트")]
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descText;
    [SerializeField] private Image frameImage;

    [Header("Rarity별 Frame Sprites")]
    [Tooltip("Common부터 Legendary 순으로 넣어주세요. Rarity enum 순서와 일치해야 합니다.")]
    [SerializeField] private Sprite[] frameSprites;

    [SerializeField] private Button slotButton;
    public Button SlotButton => slotButton;

    private void Awake()
    {
        // enum 값과 배열 길이 체크
        int rarityCount = Enum.GetValues(typeof(Rarity)).Length;  // :contentReference[oaicite:0]{index=0}
        if (frameSprites.Length != rarityCount)
            Debug.LogWarning($"[CraftingSlotUI] frameSprites 길이({frameSprites.Length})가 Rarity 개수({rarityCount})와 다릅니다.");
    }

    public void Setup(EquipmentSO eq)
    {
        // → 아이콘·이름·설명 세팅 (기존 코드)
        iconImage.sprite = eq.icon;
        nameText.text = eq.displayName;
        descText.text = eq.equipmentType.ToString();

        // → Rarity에 맞는 프레임 선택
        int idx = (int)eq.rarity;    // Rarity enum: Common=0, Uncommon=1, ... Legenday=4 :contentReference[oaicite:1]{index=1}
        if (idx >= 0 && idx < frameSprites.Length)
            frameImage.sprite = frameSprites[idx];
        else
            frameImage.sprite = frameSprites[0]; // 기본 Common
    }
}
