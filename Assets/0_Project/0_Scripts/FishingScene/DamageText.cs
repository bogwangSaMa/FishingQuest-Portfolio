using UnityEngine;
using TMPro;
using DG.Tweening;

public class DamageText : MonoBehaviour
{
    public TextMeshProUGUI damageTMP;

    /// <summary>
    /// 데미지 텍스트를 표시하고, 지정된 높이만큼 위로 이동하며 서서히 사라지는 애니메이션을 실행합니다.
    /// </summary>
    /// <param name="amount">표시할 데미지 수치</param>
    /// <param name="worldPosition">데미지 텍스트의 시작 위치 (월드 좌표)</param>
    /// <param name="isCrit">크리티컬 여부 (true면 노란색, false면 빨간색)</param>
    /// <param name="riseHeight">텍스트가 위로 이동할 높이</param>
    /// <param name="duration">애니메이션 전체 지속 시간 (이동 및 페이드아웃)</param>
    /// <param name="onComplete">애니메이션 완료 후 호출될 콜백</param>
    public void ShowDamage(int amount, Vector3 worldPosition, bool isCrit, float riseHeight, float duration, System.Action onComplete)
    {
        // 데미지 텍스트 세팅
        damageTMP.text = amount.ToString();
        damageTMP.color = isCrit ? Color.yellow : Color.red;

        // 테스트용으로 항상 (0,0,0)에서 시작하도록 함 (필요 시 worldPosition 적용 가능)
        transform.position = worldPosition;

        // 알파값 초기화 (완전 불투명)
        damageTMP.alpha = 1f;

        // DOTween Sequence를 사용해 텍스트를 위로 이동시키면서 페이드아웃 처리
        Sequence seq = DOTween.Sequence();
        seq.Append(transform.DOMoveY(transform.position.y + riseHeight, duration).SetEase(Ease.OutQuad));
        seq.Join(damageTMP.DOFade(0f, duration));
        seq.OnComplete(() => onComplete?.Invoke());
    }
}
