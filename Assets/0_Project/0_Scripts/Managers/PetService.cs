using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// 펫 도메인 전담 서비스
/// </summary>
public class PetService
{
    public static PetService Instance { get; } = new PetService();
    private PlayerDataManager _repo => PlayerDataManager.Instance;

    /*──────────────────────────── ① 이벤트 정의 ────────────────────────────*/
    /// <summary>장착 펫이 바뀌어 액티브 스킬 리스트가 달라졌음을 알리는 이벤트</summary>
    public event Action OnActiveSkillsChanged;

    /*──────────────────────────── ② 조회 계열 메서드 ──────────────────────*/
    public IReadOnlyList<PlayerPetData> GetAllPets() => _repo.playerData.playerPets;

    public IReadOnlyList<PlayerPetData> GetFilteredSortedPets(FilterCategory filter)
    {
        var allWithIdx = GetAllPets().Select((pd, idx) => (pd, idx));
        var filtered = allWithIdx.Where(x =>
        {
            if (filter == FilterCategory.All) return true;
            return _repo.petTemplates.TryGetValue(x.pd.petId, out var so) &&
                   so.category.ToString() == filter.ToString();
        });

        var equippedIds = _repo.playerData.equippedPetIds;

        var equipped = filtered.Where(x => equippedIds.Contains(x.pd.petId))
                                 .OrderByDescending(x => x.pd.starCount)
                                 .ThenByDescending(x => x.pd.Level)
                                 .Select(x => x.pd);

        var unequipped = filtered.Where(x => !equippedIds.Contains(x.pd.petId))
                                 .OrderByDescending(x => x.pd.starCount)
                                 .ThenByDescending(x => x.pd.Level)
                                 .ThenBy(x => x.idx)
                                 .Select(x => x.pd);

        return equipped.Concat(unequipped).ToList();
    }

    public IReadOnlyList<PetSO> GetAllPetSOs() => _repo.petTemplates.Values.ToList();
    public PetSO GetPetSO(string id) => _repo.petTemplates.TryGetValue(id, out var so) ? so : null;

    public IReadOnlyList<PetSO> GetEquippedPetSOs() =>
        _repo.playerData.equippedPetIds
              .Where(id => _repo.petTemplates.ContainsKey(id))
              .Select(id => _repo.petTemplates[id])
              .ToList();

    public IReadOnlyList<ActiveSkillSO> GetEquippedActiveSkills() =>
        GetEquippedPetSOs()
            .Where(so => so.activeSkill != null)
            .Select(so => so.activeSkill)
            .ToList();

    /*──────────────────────────── ③ 쓰기(장착/해제) 계열 메서드 ────────────*/
    /// <summary>
    /// 특정 슬롯에 펫을 장착·교체합니다. (최대 4개 유지)
    /// </summary>
    public void EquipPet(string petId, int slotIndex)
    {
        var list = _repo.playerData.equippedPetIds;

        // 리스트 크기 보정
        while (list.Count <= slotIndex) list.Add(null);

        list[slotIndex] = petId;

        // 4개 초과 시 뒤에서 제거
        if (list.Count > 4) list.RemoveAt(list.Count - 1);

        SaveAndNotify();
    }

    /// <summary>
    /// 지정 슬롯을 비웁니다.
    /// </summary>
    public void UnequipPet(int slotIndex)
    {
        var list = _repo.playerData.equippedPetIds;
        if (slotIndex < list.Count)
        {
            list.RemoveAt(slotIndex);
            SaveAndNotify();
        }
    }

    /// <summary>
    /// 펫 레벨업(또는 진화 등) 후에도 스킬 구성이 바뀔 수 있으므로 호출
    /// </summary>
    public void LevelUpPet(string petId)
    {
        var pet = _repo.playerData.playerPets.First(p => p.petId == petId);
        //pet.level++;
        SaveAndNotify();
    }

    /*──────────────────────────── ④ 내부 헬퍼 ────────────────────────────*/
    private void SaveAndNotify()
    {
        _repo.SavePlayerData();          // 영구 저장
        OnActiveSkillsChanged?.Invoke(); // 스킬 변경 알림
    }
}
