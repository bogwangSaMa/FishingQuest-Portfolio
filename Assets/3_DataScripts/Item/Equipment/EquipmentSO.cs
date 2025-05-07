using UnityEngine;

public enum EquipPartType { Float, Hook, Line, Reel, Rod }

[CreateAssetMenu(menuName = "Game/Item/EquipmentSO")]
public class EquipmentSO : ItemSO
{
    [Header("장비 종류")]
    public EquipPartType partType;

    [Header("장비 스탯")]
    public int attack;
    // …추가 스탯 필드…
}
