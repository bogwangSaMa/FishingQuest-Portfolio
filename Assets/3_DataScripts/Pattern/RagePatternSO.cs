using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Fishing/Patterns/RagePattern")]
public class RagePatternSO : FishPatternSO
{
    [Header("Rage Pattern Settings")]
    [Tooltip("패턴 지속 시간(초)")]
    public float duration = 3f;

    [Tooltip("초당 이동 속도")]
    public float moveSpeed = 1f;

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
