/*using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Skill/Skill")]
public class SkillSO_Old : ScriptableObject
{
    public string skillId;
    public string skillName;
    public float manaCost;
    public float cooldown;
    public float damageMultiplier = 1.0f; // 배율
    public int castCount = 1;             // 시전 횟수

    [Header("Visual & Timing")]
    public GameObject effectPrefab;     // VFX / 애니메이션 프리팹
    public string animTriggerName;   // Animator에서 사용할 Trigger 이름
    public Vector3 effectOffset;        // ← 여기에 오프셋 정보 추가

    [Header("Animation")]
    public AnimatorOverrideController overrideController;
}*/

using UnityEngine;

/// <summary>
/// 스킬의 공통 데이터 및 Activate 메서드를 정의하는 추상 베이스 클래스
/// </summary>
public abstract class SkillSO : ScriptableObject
{
    [Header("기본 정보")]
    public string skillId;
    public string skillName;
    [TextArea] public string description;
    public float cooldown;

    [Header("시각 정보")]
    [Tooltip("버튼에 표시할 아이콘")]
    public Sprite icon; 

    /// <summary>
    /// 스킬 발동 시 호출되는 메서드
    /// </summary>
    public abstract void Activate(CombatContext ctx);
}