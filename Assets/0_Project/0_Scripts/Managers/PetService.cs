using System.Collections.Generic;
using System.Linq;

/// <summary>
/// 펫 도메인 로직 전담 서비스
/// </summary>
public class PetService
{
    public static PetService Instance { get; } = new PetService();
    private PlayerDataManager _repo => PlayerDataManager.Instance;

    /// <summary>JSON에서 로드된 모든 펫 데이터(PlayerPetData) 반환 (원본 순서)</summary>
    public IReadOnlyList<PlayerPetData> GetAllPets() => _repo.playerData.playerPets;

    /// <summary>
    /// 필터 카테고리에 따른 펫 필터링 및 장착된 펫 우선 → ★ 내림 → 레벨 내림 → 원본 인덱스 오름 정렬
    /// </summary>
    public IReadOnlyList<PlayerPetData> GetFilteredSortedPets(FilterCategory filter)
    {
        // 1) 원본 리스트에 인덱스 결합
        var allWithIdx = GetAllPets().Select((pd, idx) => (pd, idx));

        // 2) 필터링
        var filtered = allWithIdx.Where(x =>
        {
            if (filter == FilterCategory.All)
                return true;
            if (!_repo.petTemplates.TryGetValue(x.pd.petId, out var so))
                return false;
            return so.category.ToString() == filter.ToString();
        });

        // 3) 장착된 펫 우선 그룹
        var equippedIds = _repo.playerData.equippedPetIds;
        var equipped = filtered
            .Where(x => equippedIds.Contains(x.pd.petId))
            .OrderByDescending(x => x.pd.starCount)
            .ThenByDescending(x => x.pd.Level)
            .Select(x => x.pd);

        // 4) 나머지 펫 정렬 (★ → 레벨 → 원본 순)
        var unequipped = filtered
            .Where(x => !equippedIds.Contains(x.pd.petId))
            .OrderByDescending(x => x.pd.starCount)
            .ThenByDescending(x => x.pd.Level)
            .ThenBy(x => x.idx)
            .Select(x => x.pd);

        // 5) 최종 합치기
        return equipped.Concat(unequipped).ToList();
    }

    /// <summary>펫 레벨업 처리 후 저장</summary>
/*    public void LevelUpPet(string petId)
    {
        var pet = _repo.playerData.playerPets.First(p => p.petId == petId);
        pet.level++;
        _repo.Save();
    }*/

    /// <summary>JSON으로 로드된 모든 PetSO 템플릿 반환</summary>
    public IReadOnlyList<PetSO> GetAllPetSOs() => _repo.petTemplates.Values.ToList();

    /// <summary>ID에 해당하는 PetSO 템플릿 반환</summary>
    public PetSO GetPetSO(string petId) => _repo.petTemplates.TryGetValue(petId, out var so) ? so : null;

    /// <summary>장착된 펫 ID 순서대로 PetSO 리스트 반환</summary>
    public IReadOnlyList<PetSO> GetEquippedPetSOs() =>
        _repo.playerData.equippedPetIds
             .Where(id => _repo.petTemplates.ContainsKey(id))
             .Select(id => _repo.petTemplates[id])
             .ToList();

    /// <summary>장착된 펫의 액티브 스킬만 모아 반환</summary>
    public IReadOnlyList<ActiveSkillSO> GetEquippedActiveSkills() =>
        GetEquippedPetSOs()
            .Where(so => so.activeSkill != null)
            .Select(so => so.activeSkill)
            .ToList();
}
