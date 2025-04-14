internal class DummySkillData_Bait : ISkillData
{
    public int HitCount => 5;
    public float DamageMultiplier => 2.0f;
    public string SkillId => "BAIT";
}

internal class DummySkillData_Ice : ISkillData
{
    public int HitCount => 5;
    public float DamageMultiplier => 0.4f;
    public string SkillId => "ICE_SPIKE";
}

internal class DummySkillData_Thunder : ISkillData
{
    public int HitCount => 3;
    public float DamageMultiplier => 0.7f;
    public string SkillId => "THUNDER_CRASH";
}

internal class DummySkillData_Poison : ISkillData
{
    public int HitCount => 8;
    public float DamageMultiplier => 0.15f;
    public string SkillId => "POISON_SHOT";
}

internal class DummySkillData_Water : ISkillData
{
    public int HitCount => 6;
    public float DamageMultiplier => 0.3f;
    public string SkillId => "WATER_WHIP";
}
