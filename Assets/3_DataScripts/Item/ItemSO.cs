using UnityEngine;

public enum ItemCategory
{
    Equipment,        // 장비
    Rune,             // 룬 (추후 스킬석 등)
    Consumable,       // 소비템(포션, 음식 등)
    Others            // 그 외(제작재료 등)
}
[CreateAssetMenu(menuName = "FishingQuest/Item/Base")]
public class ItemSO : ScriptableObject
{
    [Tooltip("아이템 고유 ID")]
    public string id;
    public string displayName;
    public Sprite icon;

    [Tooltip("아이템 카테고리")]
    public ItemCategory category;

    [Tooltip("최대 중첩 개수 (장비는 1로 설정)")]
    public int maxStack = 1;
}
