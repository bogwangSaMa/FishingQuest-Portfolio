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
    public void ShowDamage(int amount, Vector3 worldPosition, bool isCrit, float riseHeight, float duration, System.Action onComplete = null)
    {
        // 기존 시퀀스가 있다면 제거
        activeSequence?.Kill();

        damageTMP.text = amount.ToString();
        damageTMP.color = isCrit ? Color.yellow : Color.red;
        transform.position = worldPosition;
        damageTMP.alpha = 1f;

        // 새로운 시퀀스 구성
        activeSequence = DOTween.Sequence()
            .Append(transform.DOMoveY(transform.position.y + riseHeight, duration).SetEase(Ease.OutQuad))
            .Join(damageTMP.DOFade(0f, duration))
            .OnComplete(() =>
            {
                // 애니메이션 완료 후 오브젝트 비활성화 (풀링 고려)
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
