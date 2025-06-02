using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Refactored PetStatCalculator to use StatEntry/StatValue system.
/// Provides methods to compute flat+percent entries per pet and merge them.
/// </summary>
public static class PetStatCalculator
{
    /// <summary>
    /// Returns raw StatEntry list for a single pet: base stats, level-based, promotion, tier-level.
    /// </summary>
    public static List<StatEntry> CalculatePetEntries(PetSO so, PlayerPetData pet)
    {
        var entries = new List<StatEntry>();

        // 1) 기본 보너스
        if (so.baseStats != null)
            entries.AddRange(so.baseStats);

        int levels = Mathf.Max(0, pet.Level - 1);
        // 2) 전체 레벨업 보너스
        if (levels > 0 && so.statsPerLevel != null)
        {
            foreach (var e in so.statsPerLevel)
                entries.Add(new StatEntry(e.type,
                    flat: e.value.flat * levels,
                    percent: e.value.percent * levels));
        }

        // 3) Tier 정보
        int idx = Mathf.Clamp(pet.starCount - 1, 0, so.tiers.Count - 1);
        var tier = so.tiers[idx];

        // 4) 승급 보너스
        if (tier.promotionBonus != null)
            entries.AddRange(tier.promotionBonus);

        // 5) 단계별 레벨업 보너스
        if (levels > 0 && tier.statsPerLevel != null)
        {
            foreach (var e in tier.statsPerLevel)
                entries.Add(new StatEntry(e.type,
                    flat: e.value.flat * levels,
                    percent: e.value.percent * levels));
        }

        return entries;
    }

    /// <summary>
    /// Merges a list of StatEntry into a dictionary StatType->StatValue (combines flats and percents).
    /// </summary>
    public static Dictionary<StatType, StatValue> MergeEntries(IEnumerable<StatEntry> entries)
    {
        var dict = new Dictionary<StatType, StatValue>();
        foreach (var e in entries)
        {
            if (!dict.TryGetValue(e.type, out var acc))
                dict[e.type] = e.value;
            else
            {
                acc.flat += e.value.flat;
                acc.percent += e.value.percent;
                dict[e.type] = acc;
            }
        }
        return dict;
    }

    /// <summary>
    /// Calculates merged StatValue dictionary for a single pet.
    /// </summary>
    public static Dictionary<StatType, StatValue> CalculatePetBonus(PetSO so, PlayerPetData pet)
    {
        var raw = CalculatePetEntries(so, pet);
        return MergeEntries(raw);
    }

    /// <summary>
    /// Calculates merged StatValue dictionary for all equipped pets.
    /// </summary>
    public static Dictionary<StatType, StatValue> CalculateAllEquippedBonuses()
    {
        var pm = PlayerDataManager.Instance;
        var result = new Dictionary<StatType, StatValue>();

        foreach (var pet in pm.playerData.playerPets)
        {
            if (!pm.playerData.equippedPetIds.Contains(pet.petId))
                continue;

            var so = pm.petTemplates[pet.petId];
            var bonus = CalculatePetBonus(so, pet);

            // merge into result
            foreach (var kv in bonus)
            {
                if (result.TryGetValue(kv.Key, out var acc))
                {
                    acc.flat += kv.Value.flat;
                    acc.percent += kv.Value.percent;
                    result[kv.Key] = acc;
                }
                else result[kv.Key] = kv.Value;
            }
        }

        return result;
    }
}
