// EquippedPetsPanelController.cs
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class EquippedPetsPanelController : MonoBehaviour
{
    [Header("사전에 배치한 고정 4개 슬롯")]
    public EquippedPetUI[] slots;   // Inspector에 4개 연결

    public static EquippedPetsPanelController Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    void Start()
    {
        // 1) 모든 장착 펫 보너스를 가져옴
        var total = PetStatCalculator.CalculateAllEquippedBonuses();

        // 2) 주요 스탯별로 로그 출력
        LogStat(total, StatType.ATK, "ATK");
        LogStat(total, StatType.STR, "STR");
        LogStat(total, StatType.DMG, "DMG%");
        LogStat(total, StatType.CRIT, "CRIT%");
        LogStat(total, StatType.CRIT_DMG, "CRIT_DMG%");
        LogStat(total, StatType.PEN, "PEN%");
        LogStat(total, StatType.RARE_C, "RARE_C%");
        LogStat(total, StatType.BIG_C, "BIG_C%");
    }

    private void LogStat(Dictionary<StatType, StatValue> stats, StatType type, string label)
    {
        if (!stats.TryGetValue(type, out var val))
        {
            Debug.Log($"[PetStats] {label}: +0, +0%");
            return;
        }

        // flat: 정수로, percent: 소수→퍼센트로 변환
        string flatPart = val.flat != 0f ? $"+{val.flat:F0}" : "+0";
        string percentPart = val.percent != 0f
            ? $"+{(val.percent * 100f):F0}%"
            : "+0%";

        Debug.Log($"[PetStats] {label}: {flatPart} {percentPart}");
    }

    void OnEnable()
    {
        RefreshSlots();
    }

    /// <summary>
    /// 각 슬롯에 Setup 또는 Clear 호출
    /// </summary>
    public void RefreshSlots()
    {
        var pm = PlayerDataManager.Instance;
        var equipped = pm.playerData.equippedPetIds;
        var allPets = pm.playerData.playerPets;
        var templates = pm.petTemplates;

        for (int i = 0; i < slots.Length; i++)
        {
            var slot = slots[i];
            if (i < equipped.Count)
            {
                var petId = equipped[i];
                var pd = allPets.First(x => x.petId == petId);
                var so = templates[petId];

                slot.Setup(
                    petId,
                    so.icon,
                    pd.Level,
                    pd.starCount,
                    so.activeSkill,
                    so.passiveSkills
                );
            }
            else
            {
                slot.Clear();
            }
        }
    }
}
