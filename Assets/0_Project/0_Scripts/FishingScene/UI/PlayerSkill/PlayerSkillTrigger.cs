using UnityEngine;
using UnityEngine.EventSystems;
using static FishingCycleManager;

public class PlayerSkillTrigger : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private EnergyUIController energyUI;
    [SerializeField] private SkillSO playerSkill;
    [SerializeField] private BaitManager baitManager;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (FishingCycleManager.Instance.CurrentState != FishingState.Fighting)
            return;

        if (!energyUI.TryUseEnergy()) return;

        float attack = PlayerManager.Instance.GetFinalAttack();
        Vector3 pos = baitManager.GetCurrentBaitPosition();

        StartCoroutine(DamageResolver.Instance.ApplySkillDamage(
            FishingCycleManager.Instance, playerSkill, attack, pos
        ));
    }

}
