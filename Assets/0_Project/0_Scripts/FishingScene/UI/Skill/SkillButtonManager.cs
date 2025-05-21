using UnityEngine;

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
/*    public void CastSkill(ActiveSkillSO skill)
    {
        float attack = PlayerController.Instance.GetTotalDamage();
        // FishingCycleManager의 코루틴으로 데미지 계산·효과 실행
        FishingCycleManager.Instance.StartCoroutine(
            DamageResolver.Instance.ApplySkillEffect(
                FishingCycleManager.Instance,
                skill,
                attack
            )
        );
    }*/

    public void CastSkill(ActiveSkillSO skill)
    {
        float attack = PlayerController.Instance.GetTotalDamage(); // 또는 GetTotalDamage()
        var fish = DamageResolver.Instance.GetCurrentFightingFish();
        var ctx = new CombatContext
        {
            Host = PlayerController.Instance,    // 코루틴·Animator 트리거용
            Target = fish,
            BaseAttack = attack,
            TargetPosition = baitManager.GetCurrentBaitPosition(),
            EventType = TriggerType.Manual,
            Skill = skill
        };
        skill.Activate(ctx);
    }

    /// <summary>
    /// 기존 펫 스킬 버튼이 호출하던 메서드.
    /// 내부에서 CastSkill(...)을 호출하도록 변경
    /// </summary>
    public bool TryCastSkill(int slotIndex)
    {
        var petIds = PlayerDataManager.Instance.playerData.equippedPetIds;
        if (slotIndex >= petIds.Count) return false;

        var pet = PetManager.Instance.GetPetById(petIds[slotIndex]);
        if (pet == null || pet.activeSkill == null) return false;

        CastSkill(pet.activeSkill);
        return true;
    }
}
