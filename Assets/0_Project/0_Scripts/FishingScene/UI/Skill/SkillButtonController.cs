using UnityEngine;

public class SkillButtonController : MonoBehaviour
{
    [SerializeField] private SkillButton[] skillButtons;

    private void Start()
    {
        // 1) PetService로부터 장착된 액티브 스킬 리스트 조회
        var activeSkills = PetService.Instance.GetEquippedActiveSkills();

        // 2) 슬롯마다 세팅 (없는 슬롯은 비워둠)
        for (int i = 0; i < skillButtons.Length; i++)
        {
            skillButtons[i].slotIndex = i;
            if (i < activeSkills.Count)
                skillButtons[i].SetSkill(activeSkills[i]);
            //else
                //skillButtons[i].ClearSkill();  // 비어있는 슬롯 처리 (가령 아이콘 지우기 등)
        }
    }

    public void ResetAllCooldowns()
    {
        foreach (var button in skillButtons)
            button.ResetCooldown();
    }
}
