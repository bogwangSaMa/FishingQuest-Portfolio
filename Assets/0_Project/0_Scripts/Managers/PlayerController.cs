using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using System;

/// <summary>
/// 플레이어의 레벨/스탯/스킬을 관리하고, 런타임에서 실시간 스탯 계산을 수행합니다.
/// </summary>
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }

    [Header("레벨 성장 설정")]
    [Tooltip("레벨당 STR 증가량 (flat)")]
    [SerializeField] private float strPerLevelFlat = 5f;

    [Header("데미지 연산 가중치")]
    [Tooltip("STR의 기여도 비중 (flat)")]
    [SerializeField] private float strWeight = 0.2f;
    [Tooltip("DMG%의 가중치 배율")]
    [SerializeField] private float dmgWeight = 1.5f;

    // JSON에서 로드된 원시 데이터
    private PlayerData _data;

    // 런타임에만 관리하는 보너스 리스트 (장비, 패시브, 펫)
    private List<StatModifier> runtimeModifiers = new List<StatModifier>();

    // 계산된 최종 값들
    private float _totalDamage;
    private float _critRate;
    private float _totalPower;
    private List<ActiveSkillSO> _activePetSkills;

    public event Action OnStatsUpdated;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);

        PlayerDataManager.Instance.OnStatsChanged += () => {
            ApplyEquippedModifiers();
            RecalculateAllStats();
        };
    }

    void Start()
    {
        _data = PlayerDataManager.Instance.playerData;

        // ▶ 게임 시작 직후, JSON에 저장된 '현재 장착된' 장비·펫 보너스 미리 적용
        ApplyEquippedModifiers();
        RecalculateAllStats();
    }

    /// <summary>
    /// 지정된 스탯의 최종값(베이스+레벨보너스+런타임 모디파이어)을 계산합니다.
    /// flat+percent 스탯과 percent-only 스탯을 구분하여 처리합니다.
    /// </summary>
    private float GetStatValue(StatType type)
    {
        var entry = _data.baseStats.stats.First(e => e.type == type);
        float jsonFlat = entry.value.flat;
        float jsonPercent = entry.value.percent;

        // 레벨 보너스: STR만 레벨당 flat 증가
        if (type == StatType.STR)
            jsonFlat += _data.level * strPerLevelFlat;

        // 런타임 보너스 합산
        float flatBonus = runtimeModifiers.Where(m => m.Type == type).Sum(m => m.Flat);
        float percentBonus = runtimeModifiers.Where(m => m.Type == type).Sum(m => m.Percent);

        // percent-only 스탯: DMG, CRIT, CRIT_DMG
        if (type == StatType.DMG || type == StatType.CRIT || type == StatType.CRIT_DMG)
        {
            // jsonPercent + percentBonus (% 단위)
            return jsonPercent + percentBonus;
        }
        else
        {
            // flat+percent 스탯: (flat + bonus) * (1 + (percent+bonus)/100)
            float flatTotal = jsonFlat + flatBonus;
            float pctTotal = (jsonPercent + percentBonus) / 100f;
            return flatTotal * (1f + pctTotal);
        }
    }

    /// <summary>
    /// 모든 스탯을 합산해 최종 총 데미지, 치명률, 전투력을 계산하고
    /// 장착 펫의 액티브 스킬 목록도 갱신합니다.
    /// </summary>
    public void RecalculateAllStats()
    {

        // 1) 총 데미지 계산: ATK, STR, DMG만 사용
        float atk = GetStatValue(StatType.ATK);
        float str = GetStatValue(StatType.STR);
        float weightedStr = str * strWeight;
        float dmgPct = GetStatValue(StatType.DMG) / 100f;
        float dmgMul = 1f + (dmgPct * dmgWeight);
        _totalDamage = (atk + weightedStr) * dmgMul;

        // 2) 치명타 확률 (UI용)
        _critRate = GetStatValue(StatType.CRIT) / 100f;

        // 3) 전투력 계산: ATK, STR, DMG%, CRIT%, CRIT_DMG%, PEN
        _totalPower = 0f;
        _totalPower += GetStatValue(StatType.ATK);
        _totalPower += GetStatValue(StatType.STR);
        _totalPower += GetStatValue(StatType.DMG);
        _totalPower += GetStatValue(StatType.CRIT);
        _totalPower += GetStatValue(StatType.CRIT_DMG);
        _totalPower += GetStatValue(StatType.PEN);

        // 4) 장착 펫의 액티브 스킬 목록
        _activePetSkills = _data.equippedPetIds
            .Where(id => PlayerDataManager.Instance.petTemplates.ContainsKey(id))
            .Select(id => PlayerDataManager.Instance.petTemplates[id].activeSkill)
            .Where(s => s != null)
            .ToList();
    }

    /// <summary>flat 부분만 합산한 값</summary>
    public float GetFlat(StatType type)
    {
        var entry = _data.baseStats.stats.First(e => e.type == type);
        float baseFlat = entry.value.flat;
        if (type == StatType.STR)
            baseFlat += _data.level * strPerLevelFlat;
        float flatBonus = runtimeModifiers.Where(m => m.Type == type).Sum(m => m.Flat);
        return baseFlat + flatBonus;
    }

    /// <summary>percent 부분만 합산한 값 (예: 30 → 30%)</summary>
    public float GetPercent(StatType type)
    {
        var entry = _data.baseStats.stats.First(e => e.type == type);
        float basePct = entry.value.percent;
        float pctBonus = runtimeModifiers.Where(m => m.Type == type).Sum(m => m.Percent);
        return basePct + pctBonus;
    }

    /// <summary>
    /// playerData.equipped에 기록된 GUID들을 읽어와
    /// runtimeModifiers에 currentStats 항목들을 추가합니다.
    /// </summary>
    private void ApplyEquippedModifiers()
    {
        runtimeModifiers.Clear();

        // 1) 장비
        foreach (EquipmentType type in Enum.GetValues(typeof(EquipmentType)))
        {
            string guid = _data.equipped.GetSlotGuid(type);
            if (string.IsNullOrEmpty(guid))
                continue;

            var slot = InventoryManager.Instance.GetSlotByGuid(guid);
            if (slot != null && slot.currentStats != null)
                AddStatEntries(slot.currentStats);
        }

        // 2) 펫 보너스
        //    이미 Merge되어 있는 딕셔너리를 가져와 StatModifier로 변환해 한 번에 추가
        var petBonuses = PetStatCalculator.CalculateAllEquippedBonuses();
        var petMods = petBonuses
            .Select(kv => new StatModifier(kv.Key, kv.Value.flat, kv.Value.percent));
        AddModifiers(petMods);
    }

    // 외부 조회용 Getter
    public float GetTotalDamage() => _totalDamage;
    public float GetCriticalRate() => _critRate;
    public float GetTotalPower() => _totalPower;
    public float GetStat(StatType type) => GetStatValue(type);
    public IEnumerable<StatModifier> GetRuntimeModifiers() => runtimeModifiers;
    public IEnumerable<ActiveSkillSO> GetActivePetSkills() => _activePetSkills;

    // 런타임 보너스 추가/제거
    public void AddModifiers(IEnumerable<StatModifier> mods)
    {
        runtimeModifiers.AddRange(mods);
        RecalculateAllStats();
    }
    public void RemoveModifiers(IEnumerable<StatModifier> mods)
    {
        foreach (var m in mods) runtimeModifiers.Remove(m);
        RecalculateAllStats();
    }

    public void AddStatEntries(IEnumerable<StatEntry> entries)
    {
        var mods = entries
            .Select(e => new StatModifier(e.type, e.value.flat, e.value.percent));
        AddModifiers(mods);
    }

    public void RemoveStatEntries(IEnumerable<StatEntry> entries)
    {
        var mods = entries
            .Select(e => new StatModifier(e.type, e.value.flat, e.value.percent));
        RemoveModifiers(mods);
    }

    /// <summary>
    /// 모든 런타임 모디파이어를 지웁니다.
    /// </summary>
    public void ClearModifiers()
    {
        runtimeModifiers.Clear();
    }

    /// <summary>
    /// 스탯 변경이 발생했을 때, 반드시 이 함수를 호출하세요.
    /// 런타임 보너스 재적용 및 스탯 재계산을 수행합니다.
    /// </summary>
    public void RefreshAllStats()
    {
        ClearModifiers();
        ApplyEquippedModifiers();
        RecalculateAllStats();

        OnStatsUpdated?.Invoke();
    }


    // 필요 시 JSON 저장
    public void SaveProgress() => PlayerDataManager.Instance.Save();
}
