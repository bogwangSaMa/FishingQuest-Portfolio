using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Fishing/Patterns/CalmPattern")]
public class CalmPattern : ScriptableObject, IFishPattern
{
    public float duration = 3f;        // 패턴 지속 시간
    public float moveSpeed = 0.2f;      // 초당 이동 거리 (천천히 오른쪽 이동)

    private float elapsed = 0f;

    public IEnumerator Execute()
    {
        elapsed = 0f;

        Vector2 startLocalPosition = BaitManager.Instance.GetRealBaitLocalPosition();

        while (elapsed < duration)
        {
            float offsetX = moveSpeed * elapsed; // 오른쪽으로 점점 이동
            Vector2 newPos = startLocalPosition + new Vector2(offsetX, 0f);
            BaitManager.Instance.SetRealBaitLocalPosition(newPos);

            elapsed += Time.deltaTime;
            yield return null;
        }
    }
}
