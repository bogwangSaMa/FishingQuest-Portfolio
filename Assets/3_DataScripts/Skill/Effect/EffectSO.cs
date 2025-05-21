using System.Collections;
using UnityEngine;

/// <summary>
/// 스킬/버프 효과를 추상화한 클래스
/// </summary>
public abstract class EffectSO : ScriptableObject
{
    public abstract IEnumerator Apply(CombatContext ctx);
}