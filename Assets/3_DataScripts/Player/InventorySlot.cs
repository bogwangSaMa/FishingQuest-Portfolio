using System.Collections.Generic;

[System.Serializable]
public class InventorySlot
{
    public string itemId;
    public int count;
    public string guid;
    public List<StatEntry> currentStats; // JSON으로 저장·로드된 최종 스탯
}
