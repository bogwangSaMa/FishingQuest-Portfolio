using UnityEngine;

/// <summary>
/// 장착된 펫의 액티브 스킬을 관리하고 발동시키는 매니저
/// </summary>
public class SkillButtonManager : MonoBehaviour
{
    public static SkillButtonManager Instance { get; private set; }
    [SerializeField] private BaitManager baitManager;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    /// <summary>
    /// 스킬SO를 받아서 실제로 데미지를 적용하는 코어 메서드
    /// </summary>
    public void CastSkill(ActiveSkillSO skill)
    {
        float attack = PlayerController.Instance.GetTotalDamage();
        var fish = DamageResolver.Instance.GetCurrentFightingFish();
        var ctx = new CombatContext
        {
            Host = PlayerController.Instance,
            Target = fish,
            BaseAttack = attack,
            TargetPosition = baitManager.GetCurrentBaitPosition(),
            EventType = TriggerType.Manual,
            Skill = skill
        };
        skill.Activate(ctx);
    }

    /// <summary>
    /// 버튼 클릭으로 호출되는 스킬 캐스팅
    /// PetManager 대신 PetService를 사용하여 장착된 스킬을 조회합니다.
    /// </summary>
    public bool TryCastSkill(int slotIndex)
    {
        // PetService에서 장착된 액티브 스킬 목록 가져오기
        var activeSkills = PetService.Instance.GetEquippedActiveSkills();

        // 유효한 인덱스인지 확인
        if (slotIndex < 0 || slotIndex >= activeSkills.Count)
            return false;

        // 해당 슬롯의 스킬 발동
        CastSkill(activeSkills[slotIndex]);
        return true;
    }
}
