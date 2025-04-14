/// <summary>
/// 공격력 배율 계산만 담당하는 유틸리티 클래스.
/// 더 이상 FishDatabase는 사용하지 않음.
/// </summary>
public class FishingCalculator
{
    /// <summary>
    /// 플레이어 스탯과 베이팅 타이밍에 따른 공격력 배율을 적용하여 최종 공격력을 계산합니다.
    /// </summary>
    /// <param name="baseAttackPower">플레이어 기초 공격력</param>
    /// <param name="elapsedTime">베이팅 타이밍(초)</param>
    /// <returns>최종 공격력(배수 적용)</returns>
    public float CalculateFinalAttackPower(float baseAttackPower, float elapsedTime)
    {
        float multiplier = 1.0f;

        if (elapsedTime <= 0.4f)
            multiplier = 1.2f;
        else if (elapsedTime <= 0.6f)
            multiplier = 1.1f;

        return baseAttackPower * multiplier;
    }
}
