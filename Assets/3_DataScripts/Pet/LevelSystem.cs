// LevelSystem.cs
using UnityEngine;

public static class LevelSystem
{
    private static PetLevelConfig _config;
    private static PetLevelConfig config
    {
        get
        {
            if (_config == null)
                _config = Resources.Load<PetLevelConfig>("Pets/Configs/PetLevelSystem");
            return _config;
        }
    }

    // level → 다음 레벨에 필요한 XP
    public static int GetXpForNextLevel(int level)
    {
        return Mathf.FloorToInt(config.baseXp * Mathf.Pow(level, config.xpGrowth));
    }

    // 1레벨부터 targetLevel까지 누적된 총 XP
    public static int GetTotalXpForLevel(int targetLevel)
    {
        int sum = 0;
        for (int lvl = 1; lvl < targetLevel; lvl++)
            sum += GetXpForNextLevel(lvl);
        return sum;
    }

    // 누적 XP → 레벨 (1 ~ maxLevel)
    public static int GetLevelFromXp(int currentXp, int maxLevel)
    {
        int clampedXp = Mathf.Min(currentXp, GetTotalXpForLevel(maxLevel));
        int lvl = 1;
        while (lvl < maxLevel && clampedXp >= GetTotalXpForLevel(lvl + 1))
            lvl++;
        return lvl;
    }
}