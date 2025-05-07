using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Fishing/Patterns/RampagePattern")]
public class RampagePatternSO : FishPatternSO
{
    [Header("Rampage Pattern Settings")]
    [Tooltip("패턴 지속 시간(초)")]
    public float duration = 2f;

    [Tooltip("초당 이동 속도")]
    public float moveSpeed = 2f;

    public override IEnumerator Execute(PatternExecutor executor)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            Vector2 pos = executor.BaitManager.GetRealBaitLocalPosition();
            pos += Vector2.right * (moveSpeed * Time.deltaTime);
            executor.BaitManager.SetRealBaitLocalPosition(pos);

            elapsed += Time.deltaTime;
            yield return null;
        }
    }
}
