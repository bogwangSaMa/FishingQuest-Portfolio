using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Fishing/Patterns/CalmPattern")]
public class CalmPatternSO : FishPatternSO
{
    [Header("Calm Pattern Settings")]
    [Tooltip("패턴 지속 시간(초)")]
    public float duration = 3f;

    [Tooltip("초당 이동 거리")]
    public float moveSpeed = 0.2f;

    /// <summary>
    /// 천천히 우측으로 이동하는 패턴
    /// </summary>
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
