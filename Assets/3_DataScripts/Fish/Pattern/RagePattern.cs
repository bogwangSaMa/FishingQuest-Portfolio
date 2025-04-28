using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Fishing/Patterns/RagePattern")]
public class RagePattern : ScriptableObject, IFishPattern
{
    public float duration = 3f;          // 패턴 지속 시간
    public float moveSpeed = 0.5f;        // 초당 이동 거리
    public float tensionMultiplier = 1.5f; // 텐션 상승량 배수 (기본 1.5배)

    private float elapsed = 0f;


    public IEnumerator Execute()
    {
        elapsed = 0f;

        Vector2 startLocalPosition = BaitManager.Instance.GetRealBaitLocalPosition();

        while (elapsed < duration)
        {
            float offsetX = moveSpeed * elapsed;
            Vector2 newPos = startLocalPosition + new Vector2(offsetX, 0f);
            BaitManager.Instance.SetRealBaitLocalPosition(newPos);

            elapsed += Time.deltaTime;
            yield return null;
        }
    }
}
