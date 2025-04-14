public interface ISkillData
{
    int HitCount { get; }            // 총 타격 수
    float DamageMultiplier { get; }  // 기본 데미지에 곱해질 배율 (예: 0.2f)
    string SkillId { get; }          // 추적용 ID
}
