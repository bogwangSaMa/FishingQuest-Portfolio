using UnityEngine;

public class SkillButtonController : MonoBehaviour
{
    [SerializeField] private SkillButton[] skillButtons;

    private void Start()
    {
        for (int i = 0; i < skillButtons.Length; i++)
        {
            skillButtons[i].slotIndex = i;

            string petId = PlayerDataManager.Instance.playerData.equippedPetIds[i];
            PetSO pet = PetManager.Instance.GetPetById(petId);
            if (pet != null && pet.activeSkill != null)
            {
                skillButtons[i].SetSkill(pet.activeSkill);
            }
        }
    }

    public void ResetAllCooldowns()
    {
        foreach (var button in skillButtons)
        {
            button.ResetCooldown();
        }
    }

}
