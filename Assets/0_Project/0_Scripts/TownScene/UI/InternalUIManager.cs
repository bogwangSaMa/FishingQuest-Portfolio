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

    // JSON 파싱 결과: score → 응답 리스트
    private Dictionary<int, List<ResponseEntry>> responsesByScore;

    // NPC 대화 컨텍스트
    private NPCController activeNPC;
    private List<ResponseEntry> lastSamples;

    // 타이핑 상태
    private Coroutine typingCoroutine;
    private string currentFullText;

    void Awake()
    {
        Instance = this;
        dialogueOverlay.SetActive(false);
        speechBubble.SetActive(false);
        responsePanel.SetActive(false);
    }

    void Start()
    {
        var asset = Resources.Load<TextAsset>("NPC/feeling_group");
        var tmp = JsonConvert.DeserializeObject<Dictionary<string, List<ResponseEntry>>>(asset.text);
        responsesByScore = tmp.ToDictionary(kv => int.Parse(kv.Key), kv => kv.Value);
    }

    /// <summary>NPC 대화 시작</summary>
    public void StartDialogue(NPCController npc)
    {
        activeNPC = npc;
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
        // 1) NPC 참조 유지 후, 샘플링 위해 호감도 획득
        var npc = activeNPC;
        int affinity = npc.npcData.affinity_level;

        // 2) 3개 응답 샘플링
        lastSamples = SampleResponses(affinity, 3);

        // 3) 버튼/텍스트 설정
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
        // 1) 퀘스트 수락 저장
        activeNPC.AcceptQuest();

        // 2) 버튼 패널 감추기
        responsePanel.SetActive(false);

        // 3) NPC 후속 반응 (예: affinity_response) 출력
        int score = lastSamples[index].score;
        string reply = activeNPC.GetAffinityResponse(score);
        ShowText(reply);

        // 4) 이후 클릭하면 대화 종료되도록 activeNPC = null
        activeNPC = null;
    }

    /// <summary>말풍선 클릭 처리</summary>
    public void OnDialogueClicked()
    {
        // 1) 타이핑 중이면 즉시 완성
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
            dialogueText.text = currentFullText;
            return;
        }

        // 2) 플레이어 선택지 열려 있을 땐 무시
        if (responsePanel.activeSelf)
            return;

        // 3) NPC 초기 대화 중이면 다음 문장
        if (activeNPC != null)
        {
            activeNPC.AdvanceDialogue();
            return;
        }

        // 4) final NPC 응답 이후 → 완전 종료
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
    }

    private IEnumerator TypeTextRoutine(string msg)
    {
        dialogueText.text = string.Empty;
        foreach (char c in msg)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
        typingCoroutine = null;
    }

    /// <summary>
    /// 호감도 기준 가중 샘플링
    /// </summary>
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
}
