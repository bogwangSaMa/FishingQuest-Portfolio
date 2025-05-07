using System.Collections;
using UnityEngine;

/// <summary>
/// 모든 패턴 SO의 공통 베이스 클래스.
/// FishPatternSO를 상속한 SO만 PatternExecutor에서 실행할 수 있습니다.
/// </summary>
public abstract class FishPatternSO : ScriptableObject, IFishPattern
{
    [Tooltip("말풍선으로 표시할 아이콘 스프라이트")]
    public Sprite icon;

    [Header("Tension Settings")]
    [Tooltip("패턴 실행 중 텐션 상승량 배수 (기본 1×)")]
    public float tensionMultiplier = 1f;

    /// <summary>
    /// 이 패턴을 실행하는 코루틴.
    /// </summary>
    /// <param name="executor">패턴 실행 컨텍스트</param>
    public abstract IEnumerator Execute(PatternExecutor executor);
}
