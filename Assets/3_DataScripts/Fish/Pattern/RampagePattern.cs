using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Fishing/Patterns/RampagePattern")]
public class RampagePattern : ScriptableObject, IFishPattern
{
    public float duration = 2f;            // 패턴 지속 시간
    public float moveSpeed = 2f;            // 초당 이동 속도 (빠름)
    public float edgeTimeToBreak = 3f;      // 오른쪽 끝에 머무를 수 있는 시간

    private float elapsed = 0f;
    private float edgeStayTime = 0f;

    public IEnumerator Execute()
    {
        elapsed = 0f;
        edgeStayTime = 0f;

        Vector2 startLocalPosition = BaitManager.Instance.GetRealBaitLocalPosition();
        float rightLimit = 9f; // 오른쪽 끝 경계 (임시 값, 추후 공유 변수로 빼도 됨)

        while (elapsed < duration)
        {
            // 오른쪽으로 빠르게 이동
            float offsetX = moveSpeed * elapsed;
            Vector2 newPos = startLocalPosition + new Vector2(offsetX, 0f);
            BaitManager.Instance.SetRealBaitLocalPosition(newPos);

            // 오른쪽 끝에 가까워졌는지 체크
            if (newPos.x >= rightLimit - 0.5f)
            {
                edgeStayTime += Time.deltaTime;
                if (edgeStayTime >= edgeTimeToBreak)
                {
                    Debug.LogWarning("줄이 끊어졌습니다! (Rampage)");
                    // 추후 줄 끊어짐 처리 추가
                    break; // 패턴 강제 종료
                }
            }
            else
            {
                edgeStayTime = 0f; // 끝에서 멀어지면 리셋
            }

            elapsed += Time.deltaTime;
            yield return null;
        }
    }
}
