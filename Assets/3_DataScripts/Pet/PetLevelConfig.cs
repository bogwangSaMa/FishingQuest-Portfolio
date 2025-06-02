// PetLevelConfig.cs
using UnityEngine;

[CreateAssetMenu(menuName = "Config/PetLevelSystem")]
public class PetLevelConfig : ScriptableObject
{
    [Header("레벨 경험치 설계")]
    [Tooltip("레벨 1 → 2에 필요한 기본 XP")]
    public int baseXp = 50;
    [Tooltip("XP 성장 계수(예: 2.0 = level^2, 1.5 = level^1.5)")]
    public float xpGrowth = 2.0f;
}