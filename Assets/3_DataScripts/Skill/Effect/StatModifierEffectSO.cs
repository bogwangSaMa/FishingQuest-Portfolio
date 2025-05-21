using UnityEngine;
using System.Collections;

/// <summary>
/// 지정한 StatType의 스탯을 Flat 또는 Percent로 변경해 주는 EffectSO
/// </summary>
[CreateAssetMenu(menuName = "Skill/Effect/StatModifier")]
public class StatModifierEffectSO : EffectSO
{
    [Tooltip("바꿀 스탯 종류")]
    public StatType stat;

    [Tooltip("증가량: isPercent가 true면 0.1 = +10%")]
    public float value;

    [Tooltip("퍼센트(%) 방식인지, 고정치(Flat) 방식인지")]
    public bool isPercent = false;

    public override IEnumerator Apply(CombatContext ctx)
    {
        // 1) PlayerController 인스턴스 가져오기
        var pc = PlayerController.Instance;
        if (pc == null)
        {
            Debug.LogError("PlayerController가 씬에 없습니다.");
            yield break;
        }

        // 2) StatModifier 생성
        var mod = new StatModifier(stat, isPercent ? 0f : value, isPercent ? value : 0f);

        // 3) 모디파이어 추가
        pc.AddModifiers(new[] { mod });

        yield break;
    }

}
