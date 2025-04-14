using System.Collections;
using UnityEngine;

/// <summary>
/// 미끼의 포물선 비행만 담당하는 스크립트.
/// 완료 시 OnTrajectoryComplete 이벤트를 통해 알림.
/// </summary>
public class BaitTrajectory : MonoBehaviour
{
    public Vector3 startPosition;
    public Vector2 targetPosition;
    public float flightDuration;
    public float peakHeight;

    /// <summary>
    /// 비행(포물선 이동) 완료 시 발생하는 이벤트
    /// </summary>
    public System.Action OnTrajectoryComplete;

    private void Start()
    {
    }

    /// <summary>
    /// 미끼 비행을 시작합니다.
    /// </summary>
    public void StartTrajectory()
    {
        transform.position = startPosition;
        StartCoroutine(AnimateTrajectory());
    }

    private IEnumerator AnimateTrajectory()
    {
        float elapsed = 0f;
        while (elapsed < flightDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / flightDuration);

            Vector3 targetPos3D = new Vector3(targetPosition.x, targetPosition.y, startPosition.z);
            Vector3 currentPos = Vector3.Lerp(startPosition, targetPos3D, t);

            // 간단한 포물선 궤적 계산
            float parabolicOffset = 4f * peakHeight * t * (1f - t);
            currentPos.y += parabolicOffset;

            transform.position = currentPos;
            yield return null;
        }

        transform.position = new Vector3(targetPosition.x, targetPosition.y, startPosition.z);
        // 비행이 끝났으니 이벤트 호출
        OnTrajectoryComplete?.Invoke();
    }
}
