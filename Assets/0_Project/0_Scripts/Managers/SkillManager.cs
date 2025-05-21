using System.Collections.Generic;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    public static SkillManager Instance { get; private set; }

    private Dictionary<string, ActiveSkillSO> skillDict = new();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadAllSkills();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void LoadAllSkills()
    {
        ActiveSkillSO[] skills = Resources.LoadAll<ActiveSkillSO>("Skills"); // 폴더명 기준
        foreach (var skill in skills)
        {
            if (!skillDict.ContainsKey(skill.skillId))
                skillDict[skill.skillId] = skill;
            else
                Debug.LogWarning($"[SkillManager] 중복된 스킬 ID: {skill.skillId}");
        }

        Debug.Log($"[SkillManager] 총 {skillDict.Count}개의 스킬 로드 완료");
    }

    public ActiveSkillSO GetSkillById(string id)
    {
        skillDict.TryGetValue(id, out var skill);
        return skill;
    }
}
