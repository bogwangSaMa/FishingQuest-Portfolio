using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class InventoryData
{
    [Tooltip("플레이어가 사용할 수 있는 최대 슬롯 수")]
    public int maxSlots = 100;

    // 카테고리별 슬롯 리스트
    public List<InventorySlot> equipmentSlots = new();  // 장비
    public List<InventorySlot> runeSlots = new();  // 룬
    public List<InventorySlot> consumableSlots = new();  // 소비템
    public List<InventorySlot> othersSlots = new();  // 기타

    // public List<InventorySlot> slots = new();
}
