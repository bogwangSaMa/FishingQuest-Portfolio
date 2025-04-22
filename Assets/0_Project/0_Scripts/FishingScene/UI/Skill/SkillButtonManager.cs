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

    public bool TryCastSkill(int slotIndex)
    {
        var petIds = PlayerManager.Instance.playerData.equippedPetIds;
        if (slotIndex >= petIds.Count) return false;

        string petId = petIds[slotIndex];
        PetSO pet = PetManager.Instance.GetPetById(petId);
        if (pet == null || pet.skill == null) return false;

        SkillSO skill = pet.skill;

        float attack = PlayerManager.Instance.GetFinalAttack();
        Vector3 targetPos = baitManager.GetCurrentBaitPosition();

        FishingCycleManager.Instance.StartCoroutine(
            DamageResolver.Instance.ApplySkillDamage(
                FishingCycleManager.Instance, skill, attack, targetPos
            )
        );

        return true;
    }


}
