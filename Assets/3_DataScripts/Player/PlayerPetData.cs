// PlayerPetData.cs
using System;
using UnityEngine;

[Serializable]
public class PlayerPetData
{
    public string petId;
    public int currentXp;      // 누적 경험치
    public int starCount;      // ★ 단계

    // 실제 레벨 계산
    public int Level
    {
        get
        {
            var so = PetService.Instance.GetPetSO(petId);
            int maxLvl = so.tiers[Mathf.Clamp(starCount - 1, 0, so.tiers.Count - 1)].maxLevel;
            return LevelSystem.GetLevelFromXp(currentXp, maxLvl);
        }
    }

    // XP 추가 및 maxLevel 클램핑
    public void AddXp(int amount)
    {
        var so = PetService.Instance.GetPetSO(petId);
        int maxXP = LevelSystem.GetTotalXpForLevel(
            so.tiers[Mathf.Clamp(starCount - 1, 0, so.tiers.Count - 1)].maxLevel
        );
        currentXp = Mathf.Min(currentXp + amount, maxXP);
    }
}