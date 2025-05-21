/// <summary>
/// 데미지를 입힐 수 있는 대상이면 이 인터페이스를 구현합니다.
/// </summary>
public interface IDamageable
{
    /// <summary>
    /// amount만큼 데미지를 입습니다.
    /// </summary>
    /// <param name="amount">피해량</param>
    void TakeDamage(int amount);
}
