/// <summary>
/// 하나의 Flat/Percent 보너스를 나타내는 구조체
/// </summary>
public struct StatModifier
{
    public StatType Type;   // 어떤 스탯인지
    public float Flat;      // 더해질 고정값
    public float Percent;   // 추가될 백분율

    public StatModifier(StatType type, float flat = 0, float percent = 0)
    {
        Type = type;
        Flat = flat;
        Percent = percent;
    }
}
