// FishSlotUI.cs
using UnityEngine;
using UnityEngine.UI;

public class FishSlotUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private Image[] starImages;
    [SerializeField] private Image backgroundImage;

    /// <summary>
    /// 슬롯의 아이콘·별·배경을 세팅합니다.
    /// </summary>
    public void Setup(Sprite icon, FishSO.Rarity rarity, Sprite bg)
    {
        iconImage.sprite = icon;
        backgroundImage.sprite = bg;

        int count = (int)rarity + 1;
        for (int i = 0; i < starImages.Length; i++)
            starImages[i].gameObject.SetActive(i < count);
    }
}
