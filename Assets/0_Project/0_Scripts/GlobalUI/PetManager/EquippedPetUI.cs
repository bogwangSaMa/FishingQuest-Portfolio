using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
public class EquippedPetUI : MonoBehaviour, IDropHandler
{
    [Header("1) 슬롯 인덱스 (PanelController에서 세팅)")]
    public int slotIndex;

    [Header("2) 펫 프리팹 표시용 컨테이너")]
    public Transform petContainer;    // 슬롯 내 빈 GameObject
    public GameObject petPrefab;      // Inspector에 연결된 PetSlotUI 프리팹

    [Header("3) 액티브 스킬 아이콘")]
    public Image activeSkillIcon;

    [Header("4) 패시브 스킬 아이콘 (최대 3개)")]
    public Image[] passiveSkillIcons;

    private string _petId;

    /// <summary>
    /// 장착된 펫이 있으면 호출 → 슬롯에 그려주고
    /// </summary>
    public void Setup(string petId,
                      Sprite petIconSprite,
                      int level,
                      int starCount,
                      ActiveSkillSO activeSkill,
                      List<PassiveSkillSO> passiveSkills)
    {
        _petId = petId;

        // 1) PetSlotUI 복제
        foreach (Transform c in petContainer)
            Destroy(c.gameObject);

        var petSlotGO = Instantiate(petPrefab, petContainer, false);
        var petSlotUI = petSlotGO.GetComponent<PetSlotUI>();
        petSlotUI.Setup(petId, petIconSprite, level, starCount);

        // 2) 액티브 스킬
        if (activeSkill != null)
        {
            activeSkillIcon.sprite = activeSkill.icon;
            activeSkillIcon.gameObject.SetActive(true);
        }
        else activeSkillIcon.gameObject.SetActive(false);

        // 3) 패시브 스킬
        for (int i = 0; i < passiveSkillIcons.Length; i++)
        {
            if (passiveSkills != null && i < passiveSkills.Count)
            {
                passiveSkillIcons[i].sprite = passiveSkills[i].icon;
                passiveSkillIcons[i].gameObject.SetActive(true);
            }
            else passiveSkillIcons[i].gameObject.SetActive(false);
        }

        // 4) Stretch PetSlotUI to fill
        var rt = petContainer.GetChild(0).GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        // 4) Stretch PetSlotUI to fill its container (panel)

    }

    /// <summary>
    /// 빈 슬롯(펫 없음)으로 처리
    /// </summary>
    public void Clear()
    {
        _petId = null;

        // PetSlotUI 제거
        foreach (Transform c in petContainer)
            Destroy(c.gameObject);

        // 스킬 아이콘 숨김
        activeSkillIcon.gameObject.SetActive(false);
        foreach (var img in passiveSkillIcons)
            img.gameObject.SetActive(false);
    }

    /// <summary>
    /// 보유 슬롯을 드래그해 이 슬롯에 드롭했을 때
    /// </summary>
    public void OnDrop(PointerEventData eventData)
    {
        var dragged = eventData.pointerDrag?.GetComponent<PetSlotUI>();
        if (dragged == null) return;

        // 0) 드래그 고스트 제거
        dragged.CancelDrag();

        // 1) 데이터 로드
        var pm = PlayerDataManager.Instance;
        var equipped = pm.playerData.equippedPetIds;
        string petId = dragged.PetId;

        // 2) 중복 검사 (이전에 이미 장착된 펫)
        int existingIndex = equipped.IndexOf(petId);
        if (existingIndex >= 0)
        {
            // 이미 장착된 슬롯과 스왑
            if (existingIndex != slotIndex)
            {
                string otherId = (slotIndex < equipped.Count) ? equipped[slotIndex] : null;
                equipped[existingIndex] = otherId;
                equipped[slotIndex] = petId;
            }
            else
            {
                // 같은 슬롯에 드롭했으면 아무 처리 안 함
                return;
            }
        }
        else
        {
            // 3) 신규 장착 시: dropIndex < count → replace, 아니면 → append
            int dropIndex = slotIndex;
            int count = equipped.Count;

            if (dropIndex < count)
            {
                // 빈 칸이 아니면 교체
                equipped[dropIndex] = petId;
            }
            else
            {
                // 빈 칸(또는 dropIndex가 count 초과)이면 다음 빈 칸(count) 에 삽입
                equipped.Insert(count, petId);
            }

            // 4) 최대 슬롯 수(4) 초과 시 마지막 제거
            if (equipped.Count > 4)
                equipped.RemoveAt(equipped.Count - 1);
        }

        // 5) 저장 & UI 갱신
        pm.playerData.equippedPetIds = equipped;
        pm.SavePlayerData();
        EquippedPetsPanelController.Instance.RefreshSlots();
        PetManagerUI.Instance.RefreshList();

        // 장착 펫 변경에 따른 스탯 재계산 필요
        PlayerController.Instance.RefreshAllStats();
    }


}
