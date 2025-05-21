using System.Collections.Generic;
using System;
using System.Linq;

[Serializable]
public class EquippedEntry
{
    public EquipmentType type;
    public string slotGuid;
}

[Serializable]
public class EquippedData
{
    public List<EquippedEntry> entries = new List<EquippedEntry>();

    public EquippedData()
    {
        foreach (EquipmentType t in Enum.GetValues(typeof(EquipmentType)))
            entries.Add(new EquippedEntry { type = t, slotGuid = "" });
    }

    // ← 이전 Get 대신
    public string GetSlotGuid(EquipmentType t)
        => entries.Find(x => x.type == t)?.slotGuid ?? "";

    // ← 이전 Set 대신
    public void SetSlotGuid(EquipmentType t, string slotGuid)
        => entries.Find(x => x.type == t).slotGuid = slotGuid;

    // ← 이전 GetAllItemIds 대신
    public IEnumerable<string> GetAllSlotGuids()
        => entries.Select(x => x.slotGuid);
}

