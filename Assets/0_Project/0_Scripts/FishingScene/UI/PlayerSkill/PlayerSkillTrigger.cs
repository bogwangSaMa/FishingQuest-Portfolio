using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerSkillTrigger : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private EnergyUIController energyUI;
    [SerializeField] private SkillSO playerSkill;

    public void OnPointerDown(PointerEventData eventData)
    {
        // 1) 전투 중이 아닐 땐 무시
        if (FishingCycleManager.Instance.CurrentState
            != FishingCycleManager.FishingState.Fighting)
            return;

        // 2) 에너지 소모 시도
        if (!energyUI.TryUseEnergy())
            return;

        // 3) 데미지 적용
        SkillButtonManager.Instance.CastSkill(playerSkill);

        // 4) 스턴 스킬인 경우, PatternExecutor.TriggerStun() 호출
        //    (SkillSO에 stun 여부를 플래그로 넣었다면 그걸 검사)

        var bait = BaitManager.Instance.GetCurrentBait();
        if (bait != null)
        {
            var executor = bait.GetComponentInChildren<PatternExecutor>();
            if (executor != null)
                executor.TriggerStun();
            Debug.Log("스턴 실행됨");
        }

    }
}
