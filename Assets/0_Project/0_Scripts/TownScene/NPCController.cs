using UnityEngine;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;
using Random = UnityEngine.Random;
using UnityEngine.EventSystems;

/// <summary>
/// NPCController (리팩토링)
/// JSON의 quest_templates 기반으로 퀘스트 생성
/// 정규분포 가중치+랜덤으로 친밀도 레벨 선택
/// buildup 문장 단위 분리 출력
/// 콘솔에 분포·선택 확률 디버그 로그
/// persistentDataPath에 JSON 복제본 저장 및 갱신
/// </summary>
public class NPCController : MonoBehaviour
{
    [Header("NPC 식별 (JSON 파일 이름)")]
    public string npcID;

    [Header("호감도 분포 σ")]
    public float affinitySigma = 1f;

    // JSON 전체 구조
    public NPCData npcData;
    // quest_templates 리스트
    private List<QuestTemplate> templates;
    // affinity_response 매핑(score->text)
    private Dictionary<int, string> affinityResponseMap;

    // 현재 생성된 퀘스트 인스턴스
    private QuestInstance currentQuest;
    // 대사 배열 및 진행 상태
    private string[] dialogueNPC;
    private int currentIndex;
    private bool isDialogueActive;

    // 샘플링된 레벨의 확률을 저장할 필드
    private float chosenProbability;

    // 저장 경로 (persistentDataPath)
    private string savePath => Path.Combine(Application.persistentDataPath, $"NPC_{npcID}.json");

    void Awake()
    {
        LoadNPCData();
        GenerateDialogue();  // 최초 대사 생성
    }

    /// <summary>
    /// Resources에서 읽은 원본을 persistentDataPath에 복제하고,
    /// 그 후부터는 매번 복제본을 읽습니다.
    /// </summary>
    void LoadNPCData()
    {
        string json;

        if (File.Exists(savePath))
        {
            json = File.ReadAllText(savePath);
            Debug.Log($"[NPCController:{npcID}] Saved data loaded from {savePath}");
        }
        else
        {
            var asset = Resources.Load<TextAsset>($"NPC/{npcID}");
            if (asset == null)
            {
                Debug.LogError($"[NPCController:{npcID}] NPC/{npcID}.json not found in Resources");
                return;
            }

            json = asset.text;
            try
            {
                File.WriteAllText(savePath, json);
                Debug.Log($"[NPCController:{npcID}] Created persistent copy at {savePath}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[NPCController:{npcID}] Failed to write initial copy: {ex.Message}");
            }
        }

        npcData = JsonConvert.DeserializeObject<NPCData>(json);
        templates = npcData.quest_templates ?? new List<QuestTemplate>();
        affinityResponseMap = npcData.affinityResponses
            .ToDictionary(e => e.score, e => e.text);
    }

    /// <summary>
    /// 퀘스트 생성 -> 대사 배열화 (buildup 분할 + request 치환) -> dialogueNPC 설정
    /// </summary>
    public void GenerateDialogue()
    {
        GenerateQuest();

        if (currentQuest == null)
        {
            dialogueNPC = new string[0];
            return;
        }

        var dlg = currentQuest.dialogue;
        var lines = new List<string> { dlg.greeting };

        if (!string.IsNullOrEmpty(dlg.buildup))
        {
            foreach (var part in dlg.buildup.Split(new[] { ". " }, StringSplitOptions.None))
            {
                if (string.IsNullOrWhiteSpace(part)) continue;
                var sentence = part.Trim();
                if (!sentence.EndsWith(".")) sentence += ".";
                lines.Add(sentence);
            }
        }

        lines.Add(dlg.request);
        dialogueNPC = lines.ToArray();
    }

    void GenerateQuest()
    {
        int mu = Mathf.Max(1, npcData.affinity_level);
        var levelList = templates
            .Select(t => t.affinity_level)
            .Distinct()
            .OrderBy(x => x)
            .ToList();
        int n = levelList.Count;
        if (n == 0)
        {
            Debug.LogError($"[{npcID}] quest_templates가 비어 있습니다.");
            currentQuest = null;
            return;
        }

        var weights = new float[n];
        float sum = 0f;
        float twoSigmaSq = 2f * affinitySigma * affinitySigma;
        for (int i = 0; i < n; i++)
        {
            float diff = levelList[i] - mu;
            weights[i] = Mathf.Exp(-(diff * diff) / twoSigmaSq);
            sum += weights[i];
        }

        for (int i = 0; i < n; i++)
        {
            weights[i] /= sum;
            Debug.Log($"[NPC 요청 분포] 레벨 {levelList[i]} → {(weights[i] * 100f):F1}%");
        }

        float r = Random.value;
        float acc = 0f;
        int chosenLevel = levelList[n - 1];
        float chosenProb = 0f;
        for (int i = 0; i < n; i++)
        {
            acc += weights[i];
            if (r <= acc)
            {
                chosenLevel = levelList[i];
                chosenProb = weights[i];
                break;
            }
        }
        Debug.Log($"[NPC 선택] 레벨 {chosenLevel}, 확률 {(chosenProb * 100f):F1}%");

        this.chosenProbability = chosenProb;

        var candidates = templates
            .Where(t => t.affinity_level == chosenLevel)
            .ToList();
        if (candidates.Count == 0)
            candidates = new List<QuestTemplate>(templates);

        var tmpl = candidates[Random.Range(0, candidates.Count)];
        // 1) 요구량(qty)과 placeholder 준비
        var reqs = tmpl.requirements
            .Select((r, idx) => (
                item: r.item,
                qty: Random.Range(r.quantity.min, r.quantity.max + 1),
                placeholder: idx == 0 && tmpl.requirements.Count == 1
                             ? "[N]"         // 단일 요구일 땐 [N]
                             : $"[N{idx + 1}]" // 다중 요구일 땐 [N1], [N2], …
            ))
            .ToList();

        // 2) 대사 선택
        var variant = tmpl.dialogues[Random.Range(0, tmpl.dialogues.Count)];
        string requestText = variant.request;

        // 3) placeholder 치환
        foreach (var (item, qty, ph) in reqs)
            requestText = requestText.Replace(ph, qty.ToString());

        // 4) QuestInstance에 저장
        currentQuest = new QuestInstance
        {
            id = tmpl.quest_id,
            affinityLevel = tmpl.affinity_level,
            requirements = reqs.Select(x => (x.item, x.qty)).ToList(),
            reward = Random.Range(tmpl.reward.amount.min, tmpl.reward.amount.max + 1),
            dialogue = new QuestDialogue
            {
                greeting = variant.greeting,
                buildup = variant.buildup,
                request = requestText
            }
        };
    }

    void OnMouseDown()
    {
        if (EventSystem.current.IsPointerOverGameObject() ||
            (InternalUIManager.Instance != null && InternalUIManager.Instance.dialogueOverlay.activeSelf))
            return;

        if (!isDialogueActive)
            StartNPCDialogue();
    }

    void StartNPCDialogue()
    {
        isDialogueActive = true;
        currentIndex = 0;
        InternalUIManager.Instance.StartDialogue(this);
        InternalUIManager.Instance.ShowLevelInfo(currentQuest.affinityLevel, chosenProbability);
        InternalUIManager.Instance.ShowAffinity(npcData.affinity_level, npcData.affinity_total);
        InternalUIManager.Instance.ShowText(dialogueNPC[0]);
    }

    public void AdvanceDialogue()
    {
        currentIndex++;
        if (currentIndex < dialogueNPC.Length)
            InternalUIManager.Instance.ShowText(dialogueNPC[currentIndex]);
        else
        {
            InternalUIManager.Instance.ShowPlayerChoices();
            isDialogueActive = false;
        }
    }

    public void ResetDialogue()
    {
        GenerateDialogue();
        isDialogueActive = false;
        StartNPCDialogue();
    }

    public void AdjustAffinity(int delta)
    {
        npcData.affinity_total = Mathf.Max(0, npcData.affinity_total + delta);
        RecalculateAffinityLevel();
        InternalUIManager.Instance.ShowAffinity(npcData.affinity_level, npcData.affinity_total);
        SaveNPCData();
    }

    void RecalculateAffinityLevel()
    {
        var thresholds = npcData.affinity_xp_thresholds;
        if (thresholds != null && thresholds.Count > 1)
        {
            for (int lvl = thresholds.Count - 1; lvl >= 1; lvl--)
            {
                if (npcData.affinity_total >= thresholds[lvl])
                {
                    npcData.affinity_level = lvl;
                    return;
                }
            }
            npcData.affinity_level = 0;
        }
        else
        {
            npcData.affinity_level = npcData.affinity_total / 100;
        }
    }

    /// <summary>
    /// affinity 변경 후 JSON 복제본에 저장
    /// </summary>
    private void SaveNPCData()
    {
        try
        {
            var json = JsonConvert.SerializeObject(npcData, Formatting.Indented);
            File.WriteAllText(savePath, json);
            Debug.Log($"[NPCController:{npcID}] Saved data updated at {savePath}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"[NPCController:{npcID}] SaveNPCData failed: {ex.Message}");
        }
    }

    public string GetAffinityResponse(int score)
    {
        return affinityResponseMap.TryGetValue(score, out var t) ? t : affinityResponseMap[0];
    }

    // QuestInstance 내부 클래스
    private class QuestInstance
    {
        public string id;
        public int affinityLevel;
        public List<(string item, int qty)> requirements;
        public int reward;
        public QuestDialogue dialogue;
    }

    /// <summary>
    /// 플레이어가 이 퀘스트를 수락할 때 호출하세요.
    /// </summary>
    public void AcceptQuest()
    {
        if (currentQuest == null) return;

        var pd = PlayerDataManager.Instance.playerData;

        // 1) PlayerQuestData 생성
        var pquest = new PlayerQuestData
        {
            questId = currentQuest.id,
            providerNpcId = this.npcID,
            reward = new QuestReward
            {
                currency = "gold",                  // 현재 currency 를 gold 로 고정했다면
                amount = currentQuest.reward
            },
            requirements = currentQuest.requirements
                .Select(r => new QuestRequirement
                {
                    itemId = r.item,
                    requiredQuantity = r.qty,
                    currentQuantity = 0
                })
                .ToList(),
            status = QuestStatus.InProgress,
            acceptedAt = DateTime.Now
        };

        // 2) activeQuests에 추가
        pd.activeQuests.Add(pquest);

        // 3) 저장
        PlayerDataManager.Instance.SavePlayerData();
    }

    /// <summary>
    /// 대화를 강제로 완전히 취소(초기화)합니다.
    /// </summary>
    public void CancelConversation()
    {
        isDialogueActive = false;
        currentIndex = -1;
        // 원한다면 새로 GenerateDialogue() 호출해서 대사 풀을 갱신해도 좋고요.
    }
}
