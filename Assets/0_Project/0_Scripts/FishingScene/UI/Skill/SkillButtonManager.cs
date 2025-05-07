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
    public void CastSkill(SkillSO skill)
    {
        float attack = PlayerManager.Instance.GetFinalAttack();
        // FishingCycleManager의 코루틴으로 데미지 계산·효과 실행
        FishingCycleManager.Instance.StartCoroutine(
            DamageResolver.Instance.ApplySkillEffect(
                FishingCycleManager.Instance,
                skill,
                attack
            )
        );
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
        if (pet == null || pet.skill == null) return false;

        CastSkill(pet.skill);
        return true;
    }
}
