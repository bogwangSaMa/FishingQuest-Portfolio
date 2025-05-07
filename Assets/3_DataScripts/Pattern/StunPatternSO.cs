using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Fishing/Patterns/StunPattern")]
public class StunPatternSO : FishPatternSO
{
    [Header("Stun Pattern Settings")]
    [Tooltip("패턴 지속 시간(초)")]
    public float duration = 3f;

    /// <summary>
    /// 기절 상태(이동 없음). 텐션 multiplier는 FishPatternSO의 기본(1×) 사용.
    /// </summary>
    public override IEnumerator Execute(PatternExecutor executor)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            // 아무 이동도 하지 않고 시간만 흘려 보냄
            elapsed += Time.deltaTime;
            yield return null;
        }
    }
}
