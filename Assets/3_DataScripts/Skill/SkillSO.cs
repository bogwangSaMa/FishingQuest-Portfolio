using UnityEngine;

[CreateAssetMenu(menuName = "Skill/Skill")]
public class SkillSO : ScriptableObject
{
    public string skillId;
    public string skillName;
    public float manaCost;
    public float cooldown;
    public float damageMultiplier = 1.0f; // 배율
    public int castCount = 1;             // 시전 횟수
    public int hitPerCast = 1;            // 타격 횟수 (시전 당)

    [Header("Visual & Timing")]
    public GameObject effectPrefab;     // VFX / 애니메이션 프리팹
    public string animTriggerName;   // Animator에서 사용할 Trigger 이름

    [Header("Animation")]
    public AnimatorOverrideController overrideController;
}
