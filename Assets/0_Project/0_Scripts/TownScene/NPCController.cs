using UnityEngine;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;
using Random = UnityEngine.Random;
using UnityEngine.EventSystems;
using System.Collections;
using Object = UnityEngine.Object;
using System.Xml.Linq;

/// <summary>
/// NPCController (리팩토링)
/// 이제 메타 파일 대신 NPCDialogueData만 사용하여 대사 관리
/// quest → quest 필드에서 인트로 템플릿 로드
/// affinity_response → 친밀도 반응 로드
/// muttering, npc_interactions도 동일 파일에서 관리
/// </summary>
public class NPCController : MonoBehaviour
{
    // 모든 NPCController 인스턴스를 관리할 static 리스트
    public static List<NPCController> AllNPCs { get; } = new List<NPCController>();

    [Header("NPC 식별 (파일명, 확장자 제외)")]
    public string npcID;

    [Header("호감도 분포 σ")]
    public float affinitySigma = 1f;

    [Header("혼잣말 주기 (초)")]
    public float muteOffTime = 3f;
    public float muteOnTime = 2f;
    public Vector3 bubbleOffset = new Vector3(0, 2.0f, 0);


    [Header("대화 탐지 설정")]
    public float interactionRange = 2f;      // 최대 거리
    [Range(0, 180)]
    public float interactionAngle = 45f;    // 시야 반경 (절반 각도)

    bool isInteracting;
    NPCController interactionPartner;

    private NPCDialogueData dialogueData;
    private string[] mutterings;
    private List<string> targetNpcIds;

    NPCMover mover;
    SpriteRenderer spriteRenderer;
    InternalUIManager _uiMgr;
    Camera _mainCam;
    Coroutine mutteringCoroutine;
    bool originalFlipX;

    // 상호작용 중에도 원래 바라보던 방향 복원용
    bool waitingToRestoreSprite = false;

    // ──────────────────────────────────────────────────────────
    // 로드할 JSON 대사 전용 데이터
    // ──────────────────────────────────────────────────────────

    // 퀘스트 인트로 템플릿 풀 (quest 필드)
    private List<QuestTemplate> questTemplates;

    // 친밀도 반응 맵(score → 리스트 of text)
    private Dictionary<int, List<string>> affinityResponseMap;

    // 현재 생성된 퀘스트 인스턴스
    private QuestInstance currentQuest;

    // 대사 출력용 배열 & 진행 상태
    private string[] dialogueNPC;
    private int currentIndex;
    private bool isDialogueActive;

    // 샘플링된 레벨 확률
    private int currentAffinityLevel;
    private float chosenProbability;

    public int AffinityLevel { get; private set; }
    public int AffinityTotal { get; private set; }
    private int[] affinityXpThresholds;

    // 퍼시스턴트 복제 경로 (대사 전용)
    private string dialogueSavePath => Path.Combine(Application.persistentDataPath, $"NPC_{npcID}_dialogue.json");

    void Awake()
    {
        AllNPCs.Add(this);

        LoadDialogueData();
        GenerateDialogue();

/*        // 1) JSON 로드
        var asset = Resources.Load<TextAsset>($"NPC/{npcID}/npc_{npcID}_dialogue");
        dialogueData = JsonConvert.DeserializeObject<NPCDialogueData>(asset.text);
        mutterings = dialogueData.muttering.ToArray();
        targetNpcIds = dialogueData.npc_interactions
                                    .Select(x => x.target_npc_id)
                                    .ToList();*/

        // 2) 컴포넌트 캐시
        mover = GetComponent<NPCMover>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        _uiMgr = FindFirstObjectByType<InternalUIManager>();
        _mainCam = Camera.main;
    }
    void OnDestroy()
    {
        // 1) 말풍선 먼저 정리
        if (_uiMgr != null)
            _uiMgr.UnregisterMutteringBubble(this);

        // 2) 전역 리스트에서 제거
        AllNPCs.Remove(this);
    }

    void Start()
    {
        // 말풍선 준비
        _uiMgr.RegisterMutteringBubble(this, _mainCam, bubbleOffset);

        // muttering & 탐지 코루틴 시작 (mutteringCoroutine 저장)
        mutteringCoroutine = StartCoroutine(MutteringLoop());
        StartCoroutine(DetectLoop());
    }

    IEnumerator DetectLoop()
    {
        var wait = new WaitForSeconds(0.1f);
        while (true)
        {
            DetectTargets();
            yield return wait;
        }
    }

    void DetectTargets()
    {
        if (isInteracting) return;

        // 레이 방향: flipX에 따라 좌/우
        Vector3 faceDir = spriteRenderer.flipX
                          ? -transform.right
                          : transform.right;

        Debug.DrawRay(transform.position, faceDir * interactionRange, Color.red);

        foreach (var other in AllNPCs)
        {
            if (other == this || other.isInteracting) continue;
            if (!targetNpcIds.Contains(other.npcID)) continue;

            Vector3 toOther = other.transform.position - transform.position;
            float dist = toOther.magnitude;
            if (dist > interactionRange) continue;

            float angle = Vector3.Angle(faceDir, toOther);
            if (angle > interactionAngle) continue;

            // 감지 완료 → 대화 코루틴 시작
            StartCoroutine(InteractionWith(other));
            break;
        }
    }

    public void StopMuttering()
    {
        if (mutteringCoroutine != null)
        {
            StopCoroutine(mutteringCoroutine);
            mutteringCoroutine = null;
        }
        _uiMgr.HideMuttering(this);
    }

    public void StartMuttering()
    {
        if (mutteringCoroutine == null)
            mutteringCoroutine = StartCoroutine(MutteringLoop());
    }
    // ──────────────────────────────────────────────────────────
    // 상호작용 코루틴
    // ──────────────────────────────────────────────────────────
    IEnumerator InteractionWith(NPCController other)
    {
        // ■ 1) 플래그 및 이동 멈춤
        isInteracting = other.isInteracting = true;
        interactionPartner = other;
        StopMovement(); other.StopMovement();

        // ■ 2) muttering 중단
        StopMuttering();
        other.StopMuttering();

        // ■ 3) 실제 대화: npc_interactions에서 가져온 lines 순회
        var entry = dialogueData.npc_interactions
                        .FirstOrDefault(x => x.target_npc_id == other.npcID);
        if (entry != null)
        {
            foreach (var line in entry.lines)
            {
                // 말하는 사람의 버블에 텍스트 띄우기
                if (line.speaker == this.npcID)
                {
                    _uiMgr.ShowMuttering(this, line.text);
                    _uiMgr.HideMuttering(other);
                }
                else
                {
                    _uiMgr.ShowMuttering(other, line.text);
                    _uiMgr.HideMuttering(this);
                }
                yield return new WaitForSeconds(2f);
            }
        }

        // 대화 끝나면 말풍선 모두 숨김
        _uiMgr.HideMuttering(this);
        _uiMgr.HideMuttering(other);

        // ■ 4) 이동 재개 & muttering 재시작
        ResumeMovement(); other.ResumeMovement();

        StartMuttering();
        other.StartMuttering();

        // ■ 5) 재탐지 차단: 서로 충분히 멀어질 때까지 대기
        yield return new WaitUntil(() =>
            Vector3.Distance(transform.position, other.transform.position) > interactionRange
        );

        // ■ 6) 플래그 해제
        isInteracting = other.isInteracting = false;
        interactionPartner = null;
    }


    // ──────────────────────────────────────────────────────────
    // 예시 메서드: 이동 제어
    // ──────────────────────────────────────────────────────────
    void StopMovement()
    {
        if (mover != null) mover.enabled = false;
        var rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;
        var anim = GetComponent<Animator>();
        if (anim != null) anim.SetBool("isWalking", false);
    }

    void ResumeMovement()
    {
        if (mover != null) mover.enabled = true;
    }

    // ──────────────────────────────────────────────────────────
    // 예시 메서드: 바라보는 방향 맞추기 (스프라이트 뒤집기)
    // ──────────────────────────────────────────────────────────
    void FaceTowards(Vector3 targetPos)
    {
        if (targetPos.x > transform.position.x)
            transform.localScale = new Vector3(1, 1, 1);  // 오른쪽
        else
            transform.localScale = new Vector3(-1, 1, 1);  // 왼쪽
    }

    void OnTargetDetected(NPCController target)
    {
        // 여기에 “서로 멈추고 대화 시작” 로직을 연결
        Debug.Log($"{npcID} 이(가) {target.npcID} 을(를) 마주쳤습니다!");
        // 예) StopMovement(), InternalUIManager.ShowConversation(this, target) 등 호출
    }

    IEnumerator MutteringLoop()
    {
        while (true)
        {
            _uiMgr.HideMuttering(this);
            yield return new WaitForSeconds(muteOffTime);

            _uiMgr.ShowMuttering(this,
                mutterings[Random.Range(0, mutterings.Length)]);
            yield return new WaitForSeconds(muteOnTime);
        }
    }

    /// <summary>
    /// Resources/NPC/{npcID}_dialogue.json 읽어와서
    /// 퍼시스턴트 복제본으로 저장 후 로드
    /// </summary>
    void LoadDialogueData()
    {
        // folder = npcID, fileName도 npcID 에 _dialogue/_feeling 을 붙인 형태로
        string folder = npcID;                                  // "marius_001"
        string filePrefix = npcID;                              // 동일하게 사용

        /*        // Resources 경로: "NPC/{folder}/{filePrefix}_dialogue"
                var asset = Resources.Load<TextAsset>($"NPC/{folder}/npc_{filePrefix}_dialogue");
                if (asset == null)
                {
                    Debug.LogError($"[NPCController:{npcID}] Resources/NPC/{folder}/{filePrefix}_dialogue.json not found");
                    return;
                }

                // persistentDataPath 복제 및 로드 로직도 동일하게 folder+filePrefix 로 구성
                string saveFile = $"NPC_{filePrefix}_dialogue.json";
                string savePath = Path.Combine(Application.persistentDataPath, saveFile);
                if (!File.Exists(savePath))
                    File.WriteAllText(savePath, asset.text);*/

        // 퍼시스턴트에 복제해 둔 JSON 경로
        string saveFile = $"NPC_{filePrefix}_dialogue.json";
        string savePath = Path.Combine(Application.persistentDataPath, saveFile);

        string jsonText;
        if (File.Exists(savePath))
        {
            // ① 먼저 퍼시스턴트 복제본을 읽기
            jsonText = File.ReadAllText(savePath);
        }
        else
        {
            // ② 없으면 Resources에서 로드 후 복제
            var asset = Resources.Load<TextAsset>($"NPC/{folder}/npc_{filePrefix}_dialogue");
            if (asset == null)
            {
                Debug.LogError($"[NPCController:{npcID}] Resources/NPC/{folder}/npc_{filePrefix}_dialogue.json not found");
                return;
            }
            jsonText = asset.text;
            File.WriteAllText(savePath, jsonText);
        }

        dialogueData = JsonConvert.DeserializeObject<NPCDialogueData>(jsonText);

        mutterings = dialogueData.muttering?.ToArray() ?? Array.Empty<string>();

        targetNpcIds = dialogueData.npc_interactions
                        .Select(x => x.target_npc_id)
                        .ToList();

        questTemplates = dialogueData.quest;
        affinityResponseMap = dialogueData.affinity_response
            .ToDictionary(e => e.score, e => e.text);

        // JSON에서 복사
        AffinityLevel = dialogueData.affinity_level;
        AffinityTotal = dialogueData.affinity_total;
        affinityXpThresholds = dialogueData.affinity_xp_thresholds;
    }

    /// <summary>
    /// 퀘스트 생성 → 대사 행 단위 분할 → dialogueNPC 세팅
    /// </summary>
    public void GenerateDialogue()
    {
        GenerateQuestIntro();
        if (currentQuest == null)
        {
            dialogueNPC = new string[0];
            return;
        }

        var dlg = currentQuest.dialogue;
        var list = new List<string> { dlg.greeting };
        if (!string.IsNullOrWhiteSpace(dlg.buildup))
        {
            foreach (var part in dlg.buildup.Split(new[] { ". " }, StringSplitOptions.None))
            {
                var s = part.Trim();
                if (s == "") continue;
                if (!s.EndsWith(".")) s += ".";
                list.Add(s);
            }
        }
        list.Add(dlg.request);
        dialogueNPC = list.ToArray();
    }

    void GenerateQuestIntro()
    {

        int mu = AffinityLevel; // 현재 친밀도 레벨 정보가 없으므로 기본 1 사용
        var levels = questTemplates.Select(t => t.affinity_level).Distinct().OrderBy(x => x).ToList();
        if (levels.Count == 0)
        {
            Debug.LogError($"[{npcID}] questTemplates 비어 있음");
            currentQuest = null;
            return;
        }

        int n = levels.Count;
        var weights = new float[n];
        float sum = 0f, twoSigmaSq = 2f * affinitySigma * affinitySigma;
        for (int i = 0; i < n; i++)
        {
            float d = levels[i] - mu;
            weights[i] = Mathf.Exp(-(d * d) / twoSigmaSq);
            sum += weights[i];
        }
        for (int i = 0; i < n; i++) weights[i] /= sum;

        float r = Random.value, acc = 0f;
        int chosenLevel = levels.Last();
        float chosenProb = 0f;
        for (int i = 0; i < n; i++)
        {
            acc += weights[i];
            if (r <= acc)
            {
                chosenLevel = levels[i];
                chosenProb = weights[i];
                break;
            }
        }
        currentAffinityLevel = chosenLevel;
        chosenProbability = chosenProb;
        Debug.Log($"[NPCController:{npcID}] 선택 레벨 {chosenLevel}, 확률 {chosenProbability * 100f:F1}%");

        var pool = questTemplates.Where(t => t.affinity_level == chosenLevel).ToList();
        if (pool.Count == 0) pool = questTemplates.ToList();
        var pick = pool[Random.Range(0, pool.Count)];

        // 요구량 치환
        var reqs = pick.requirements.Select((r, idx) => (
            item: r.item,
            qty: Random.Range(r.quantity.min, r.quantity.max + 1),
            ph: (idx == 0 && pick.requirements.Count == 1) ? "[N]" : $"[N{idx + 1}]"
        )).ToList();

        var variant = pick.dialogues[Random.Range(0, pick.dialogues.Count)];
        string reqText = variant.request;
        foreach (var x in reqs) reqText = reqText.Replace(x.ph, x.qty.ToString());

        currentQuest = new QuestInstance
        {
            id = pick.quest_id,
            affinityLevel = pick.affinity_level,
            requirements = reqs.Select(x => (x.item, x.qty)).ToList(),
            reward = Random.Range(pick.reward.amount.min, pick.reward.amount.max + 1),
            dialogue = new QuestDialogue
            {
                greeting = variant.greeting,
                buildup = variant.buildup,
                request = reqText
            }
        };
    }

    void OnMouseDown()
    {
        if (EventSystem.current.IsPointerOverGameObject() ||
            InternalUIManager.Instance.dialogueOverlay.activeSelf)
            return;
        if (!isDialogueActive)
            StartNPCDialogue();
    }

    void StartNPCDialogue()
    {
        Debug.Log($"[StartNPCDialogue] _uiMgr={(InternalUIManager.Instance == null ? "NULL" : "OK")}, " +
              $"dialogueOverlay={(InternalUIManager.Instance?.dialogueOverlay == null ? "NULL" : "OK")}, " +
              $"currentQuest={(currentQuest == null ? "NULL" : "OK")}");

        isDialogueActive = true;
        currentIndex = 0;
        InternalUIManager.Instance.StartDialogue(this);
        // 선택 레벨 UI
        InternalUIManager.Instance.ShowLevelInfo(currentQuest.affinityLevel, chosenProbability);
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

    /// <summary>
    /// 플레이어가 선택한 점수(score)에 대한 NPC 반응
    /// </summary>
    public string GetAffinityResponse(int score)
    {
        if (affinityResponseMap.TryGetValue(score, out var texts) && texts.Count > 0)
            return texts[Random.Range(0, texts.Count)];
        // 기본 반응
        return affinityResponseMap.TryGetValue(0, out var zeroList) && zeroList.Count > 0
            ? zeroList[0]
            : string.Empty;
    }

    /// <summary>
    /// 플레이어가 이 퀘스트를 수락할 때 호출
    /// </summary>
    public void AcceptQuest()
    {
        if (currentQuest == null) return;
        var pd = PlayerDataManager.Instance.playerData;
        var pquest = new PlayerQuestData
        {
            questId = currentQuest.id,
            providerNpcId = npcID,
            reward = new QuestReward { currency = "gold", amount = currentQuest.reward },
            requirements = currentQuest.requirements.Select(r => new QuestRequirement
            {
                itemId = r.item,
                requiredQuantity = r.qty,
                currentQuantity = 0
            }).ToList(),
            status = QuestStatus.InProgress,
            acceptedAt = DateTime.Now
        };
        pd.activeQuests.Add(pquest);
        PlayerDataManager.Instance.SavePlayerData();
    }

    /// <summary>
    /// 대화 강제 종료
    /// </summary>
    public void CancelConversation()
    {
        isDialogueActive = false;
        currentIndex = -1;
    }

    // 내부 퀘스트 인스턴스 구조
    private class QuestInstance
    {
        public string id;
        public int affinityLevel;
        public List<(string item, int qty)> requirements;
        public int reward;
        public QuestDialogue dialogue;
    }

    /// <summary>
    /// 현재 대사 인덱스에 해당하는 문장을 반환합니다.
    /// DebugUIManager에서 리셋 직후 첫 줄을 보여주기 위해 사용합니다.
    /// </summary>
    public string GetCurrentLine()
    {
        if (dialogueNPC != null &&
            currentIndex >= 0 &&
            currentIndex < dialogueNPC.Length)
        {
            return dialogueNPC[currentIndex];
        }
        return string.Empty;
    }

    /// <summary>
    /// 디버그 패널에서 plus/minus 버튼으로 호출합니다.
    /// </summary>
    public void AdjustAffinity(int delta)
    {
        // 1) 경험치 증감
        AffinityTotal = Mathf.Max(0, AffinityTotal + delta);

        // 2) 레벨 재계산
        for (int lvl = affinityXpThresholds.Length - 1; lvl >= 0; lvl--)
        {
            if (AffinityTotal >= affinityXpThresholds[lvl])
            {
                AffinityLevel = lvl;
                break;
            }
        }

        // 3) 메모리상의 dialogueData도 갱신
        dialogueData.affinity_level = AffinityLevel;
        dialogueData.affinity_total = AffinityTotal;

        // 4) JSON 파일로 덮어쓰기 (persistentDataPath에 복제본을 쓰는 경우)
        string path = dialogueSavePath;  // 이미 정의해 둔 경로
        var json = JsonConvert.SerializeObject(dialogueData, Formatting.Indented);
        File.WriteAllText(path, json);

        // 5) UI 갱신
        InternalUIManager.Instance?.ShowAffinity(AffinityLevel, AffinityTotal);
        //DebugUIManager.Instance?.UpdateAffinityDisplay(AffinityLevel, AffinityTotal);
    }

    /// <summary>
    /// External UIManager가 샘플링된 NPC 친밀도 레벨을 얻어갈 수 있도록 노출
    /// </summary>
    public int CurrentAffinityLevel => currentAffinityLevel;

    public float CurrentAffinityProbability => chosenProbability;
}
