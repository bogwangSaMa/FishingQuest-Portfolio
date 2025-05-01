using UnityEngine;
using TMPro;
using DG.Tweening;

public class DamageText : MonoBehaviour
{
    public TextMeshProUGUI damageTMP;

    private Sequence activeSequence;

    /// <summary>
    /// 데미지 텍스트를 표시하고, 지정된 높이만큼 위로 이동하며 서서히 사라지는 애니메이션을 실행합니다.
    /// </summary>
    /// <param name="amount">표시할 데미지 수치</param>
    /// <param name="worldPosition">데미지 텍스트의 시작 위치 (월드 좌표)</param>
    /// <param name="isCrit">크리티컬 여부 (true면 노란색, false면 빨간색)</param>
    /// <param name="riseHeight">텍스트가 위로 이동할 높이</param>
    /// <param name="duration">애니메이션 전체 지속 시간 (이동 및 페이드아웃)</param>
    /// <param name="onComplete">애니메이션 완료 후 호출될 콜백</param>
    public void ShowDamage(
    int amount,
    Vector3 worldPosition,
    bool isCrit,
    float riseHeight,
    float moveDuration = 0.2f,
    float fadeDuration = 0.5f,
    System.Action onComplete = null)
    {
        activeSequence?.Kill();

        damageTMP.text = amount.ToString();
        damageTMP.color = isCrit ? Color.yellow : Color.red;
        transform.position = worldPosition;
        transform.localScale = Vector3.one;        // ← 스케일 초기화
        damageTMP.alpha = 1f;

        float pauseTime = 0f;

        activeSequence = DOTween.Sequence()
            // 0) 팝인 효과: 처음 1.3배에서 0.1초 동안 정상 스케일로 축소
            .Append(transform
                .DOScale(1f, 0.2f)       // 목적 스케일
                .From(1.5f)              // 시작 스케일
                .SetEase(Ease.OutBack))  // 탄력 있는 축소 효과
                                         // 1) 위치 이동
            .Append(transform
                .DOMoveY(transform.position.y + riseHeight, moveDuration)
                .SetEase(Ease.OutQuad))
            // 2) 대기
            .AppendInterval(pauseTime)
            // 3) 페이드아웃
            .Append(damageTMP
                .DOFade(0f, fadeDuration)
                .SetEase(Ease.Linear))
            .OnComplete(() =>
            {
                gameObject.SetActive(false);
                onComplete?.Invoke();
            });
    }



    private void OnDisable()
    {
        // 비활성화될 때 시퀀스 정리
        activeSequence?.Kill();
        activeSequence = null;
    }
}
