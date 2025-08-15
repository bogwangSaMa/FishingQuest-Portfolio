using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Newtonsoft.Json;
using Random = UnityEngine.Random;

public class InternalUIManager : MonoBehaviour
{
    public static InternalUIManager Instance { get; private set; }

    [Header("UI 연결")] public GameObject dialogueOverlay;
    [Header("UI 연결")] public GameObject speechBubble;
    [Header("UI 연결")] public TextMeshProUGUI dialogueText;

    [Header("대화 타이핑 속도")] public float typingSpeed = 0.05f;

    [Header("플레이어 선택지")] public GameObject responsePanel;
    [Header("플레이어 선택지")] public Button[] responseButtons; // length 3
    [Header("플레이어 선택지")] public TextMeshProUGUI[] responseTexts; // length 3

    [Header("호감도/레벨 표시")] public TextMeshProUGUI affinityText;
    [Header("호감도/레벨 표시")] public TextMeshProUGUI levelInfoText;

    [Header("응답 JSON (σ 조절)")] public float responseSigma = 3f;

    [Header("혼잣말 버블 프리팹")]
    [SerializeField] GameObject _mutteringPrefab;

    // JSON 파싱 결과: score → 응답 리스트 (기존 ResponseEntry 그대로)
    private Dictionary<int, List<ResponseEntry>> responsesByScore;

    // NPC 대화 컨텍스트
    private NPCController activeNPC;
    private List<ResponseEntry> lastSamples;

    // 타이핑 상태
    private Coroutine typingCoroutine;
    private string currentFullText;

    // NPCController별 인스턴스 관리
    Dictionary<NPCController, MutteRingBubbleController> _bubbles
        = new Dictionary<NPCController, MutteRingBubbleController>();

    float _prevFixedDelta;

    void Awake()
    {
        Instance = this;
        dialogueOverlay.SetActive(false);
        speechBubble.SetActive(false);
        responsePanel.SetActive(false);
    }

    /*    void Start()
        {
            // 1) 새로운 feeling JSON 로드 (Resources/NPC/npc_marius_feeling.json)
            var asset = Resources.Load<TextAsset>("NPC/marius/npc_marius_feeling");
            if (asset == null)
            {
                Debug.LogError("[InternalUIManager] npc_marius_feeling.json을 찾을 수 없습니다.");
                return;
            }

            // 2) NPCFeelingData로 파싱
            var feelingData = JsonConvert.DeserializeObject<NPCFeelingData>(asset.text);

            // 3) Dictionary<int,List<ResponseEntry>>로 매핑
            responsesByScore = feelingData.ByScore
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value
                               .Select(fr => new ResponseEntry
                               {
                                   id = fr.ResponseId,
                                   refined = fr.Text,
                                   score = kvp.Key
                               })
                               .ToList()
                );
        }*/

    /// <summary>NPC 대화 시작</summary>
    public void StartDialogue(NPCController npc)
    {
        PauseGame();
        activeNPC = npc;

        // 기존처럼 감정 데이터를 로드
        LoadFeelingData(npc.npcID);

        // 두 텍스트를 즉시 초기화
        ShowAffinity(npc.AffinityLevel, npc.AffinityTotal);
        // 필요하다면 레벨·확률도 바로 보여주기
        ShowLevelInfo(npc.CurrentAffinityLevel, npc.CurrentAffinityProbability);

        dialogueOverlay.SetActive(true);
        speechBubble.SetActive(true);
        DebugUIManager.Instance.Show(npc);
    }

    /// <summary>한 글자씩 타이핑 출력</summary>
    public void ShowText(string text)
    {
        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        currentFullText = text;
        dialogueText.text = string.Empty;
        typingCoroutine = StartCoroutine(TypeTextRoutine(text));
    }

    /// <summary>호감도 UI 갱신</summary>
    public void ShowAffinity(int level, int total)
    {
        affinityText.text = $"호감도 Lv.{level} 총량: {total}";
    }

    /// <summary>NPC 요청 레벨·확률 UI</summary>
    public void ShowLevelInfo(int level, float probability)
    {
        levelInfoText.text = $"선택 레벨: {level}  (확률: {probability * 100f:F1}%)";
    }

    /// <summary>플레이어 선택지 3개 생성</summary>
    public void ShowPlayerChoices()
    {
        var npc = activeNPC;
        int affinity = npc.CurrentAffinityLevel;

        // 3개 샘플링
        lastSamples = SampleResponses(affinity, responseButtons.Length);

        // 버튼 세팅
        for (int i = 0; i < responseButtons.Length; i++)
        {
            var entry = i < lastSamples.Count ? lastSamples[i] : null;
            responseTexts[i].text = entry != null
                ? $"{entry.refined}  (점수:{entry.score})"
                : string.Empty;

            responseButtons[i].onClick.RemoveAllListeners();
            int idx = i;
            responseButtons[i].onClick.AddListener(() => OnPlayerSelected(idx));
        }

        responsePanel.SetActive(true);
    }

    /// <summary>플레이어 선택 후 NPC 응답 출력</summary>
    private void OnPlayerSelected(int index)
    {
        // (1) 퀘스트 수락
        activeNPC.AcceptQuest();

        // (2) 선택지 숨기기
        responsePanel.SetActive(false);

        // (3) NPC 후속 반응
        int score = lastSamples[index].score;
        string reply = activeNPC.GetAffinityResponse(score);
        ShowText(reply);

        // (4) 종료 대기
        activeNPC = null;
    }

    /// <summary>말풍선 클릭 처리</summary>
    public void OnDialogueClicked()
    {
        // 1) 타이핑 중 즉시 완성
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
            dialogueText.text = currentFullText;
            return;
        }

        // 2) 선택지 열려있으면 무시
        if (responsePanel.activeSelf)
            return;

        // 3) 대화 진행
        if (activeNPC != null)
        {
            activeNPC.AdvanceDialogue();
            return;
        }

        // 4) 완전 종료
        HideOverlay();
    }

    /// <summary>대화 UI 전부 숨김</summary>
    public void HideOverlay()
    {
        if (activeNPC != null)
        {
            activeNPC.CancelConversation();
            activeNPC = null;
        }
        dialogueOverlay.SetActive(false);
        speechBubble.SetActive(false);
        responsePanel.SetActive(false);
        DebugUIManager.Instance.Hide();
        ResumeGame();
    }

    private IEnumerator TypeTextRoutine(string msg)
    {
        dialogueText.text = string.Empty;
        foreach (char c in msg)
        {
            dialogueText.text += c;
            yield return new WaitForSecondsRealtime(typingSpeed);
            //yield return new WaitForSeconds(typingSpeed);
        }
        typingCoroutine = null;
    }

    /// <summary>호감도 기준 가중 샘플링</summary>
    private List<ResponseEntry> SampleResponses(int affinity, int count)
    {
        var scores = responsesByScore.Keys.ToList();
        int n = scores.Count;
        float[] raw = new float[n];
        float sum = 0f;
        float twoSigmaSq = 2f * responseSigma * responseSigma;

        for (int i = 0; i < n; i++)
        {
            float d = scores[i] - affinity;
            raw[i] = Mathf.Exp(-(d * d) / twoSigmaSq);
            sum += raw[i];
        }
        for (int i = 0; i < n; i++)
            raw[i] /= sum;

        var chosen = new List<ResponseEntry>();
        var used = new HashSet<string>();

        while (chosen.Count < count)
        {
            float r = Random.value;
            float acc = 0f;
            int pick = scores.Last();
            for (int i = 0; i < n; i++)
            {
                acc += raw[i];
                if (r <= acc) { pick = scores[i]; break; }
            }
            var bucket = responsesByScore[pick];
            var entry = bucket[Random.Range(0, bucket.Count)];
            if (used.Add(entry.id))
                chosen.Add(entry);
        }

        return chosen;
    }

    private void LoadFeelingData(string npcID)
    {
        // 폴더와 파일명을 npcID에 맞춰 자동으로 구성
        // Resources/NPC/{npcID}/{npcID}_feeling.json
        var asset = Resources.Load<TextAsset>($"NPC/{npcID}/npc_{npcID}_feeling");
        if (asset == null)
        {
            Debug.LogError($"[InternalUIManager] Resources/NPC/{npcID}/{npcID}_feeling.json not found");
            return;
        }

        var feelingData = JsonConvert.DeserializeObject<NPCFeelingData>(asset.text);
        responsesByScore = feelingData.ByScore
            .ToDictionary(
                kv => kv.Key,
                kv => kv.Value
                           .Select(fr => new ResponseEntry
                           {
                               id = fr.ResponseId,
                               refined = fr.Text,
                               score = kv.Key
                           })
                           .ToList()
            );
    }

    public void RegisterMutteringBubble(NPCController npc, Camera cam, Vector3 worldOffset)
    {
        if (_bubbles.ContainsKey(npc)) return;
        var go = Instantiate(_mutteringPrefab, this.transform);
        go.transform.SetAsFirstSibling();
        var ctrl = go.GetComponent<MutteRingBubbleController>();
        ctrl.Initialize(npc.transform, cam, worldOffset);
        _bubbles[npc] = ctrl;
    }

    public void ShowMuttering(NPCController npc, string message)
    {
        if (!_bubbles.ContainsKey(npc)) return;
        _bubbles[npc].Show(message);
    }

    public void HideMuttering(NPCController npc)
    {
        if (!_bubbles.ContainsKey(npc)) return;
        _bubbles[npc].Hide();
    }

    public void PauseGame()
    {
        // 1) 이전 값 백업
        _prevFixedDelta = Time.fixedDeltaTime;
        // 2) 타임스케일 0 으로 설정
        Time.timeScale = 0f;
        Time.fixedDeltaTime = 0f;
    }

    public void ResumeGame()
    {
        // 1) 타임스케일 복원
        Time.timeScale = 1f;
        // 2) FixedDelta 복원
        Time.fixedDeltaTime = _prevFixedDelta;
    }

    /// <summary>
    /// NPC가 사라질 때 호출해서 버블을 제거합니다.
    /// </summary>
    public void UnregisterMutteringBubble(NPCController npc)
    {
        if (_bubbles.TryGetValue(npc, out var bubbleCtrl))
        {
            // 말풍선 GameObject 파괴
            Destroy(bubbleCtrl.gameObject);
            // 딕셔너리에서 제거
            _bubbles.Remove(npc);
        }
    }
}
