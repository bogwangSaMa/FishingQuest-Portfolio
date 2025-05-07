using System.Collections;

/// <summary>
/// 물고기 행동 패턴 인터페이스
/// Execute 코루틴에 PatternExecutor 컨텍스트를 전달받습니다.
/// </summary>
public interface IFishPattern
{
    /// <param name="executor">
    /// 현재 전투 컨텍스트:
    /// - executor.BaitManager: 미끼 위치 제어
    /// - executor.StatController: 물고기 스탯 제어
    /// - executor.UIController: 물고기 UI 제어
    /// </param>
    IEnumerator Execute(PatternExecutor executor);
}
