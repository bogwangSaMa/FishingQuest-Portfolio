using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// InternalUIManager는 다음 역할을 담당합니다:
/// 1) NPCController로부터 '대화 시작(StartDialogue)' 요청을 받으면 Overlay+말풍선을 켜고,
///    초기 NPC 대사를 한 글자씩 타이핑해서 보여 줍니다.
/// 2) NPC 대사가 모두 끝난 뒤, UIManager 내부에 하드코딩된 “플레이어 응답 3개” 버튼을 띄웁니다.
///    (이때 activeNPC를 null로 만들어 더 이상의 NPCController 호출을 막음)
/// 3) 플레이어가 버튼을 클릭하면, 해당 버튼만 사라지고,
///    UIManager 내부에 하드코딩된 “NPC 후속 반응”을 한 글자씩 타이핑하여 보여 줍니다.
/// 4) NPC 후속 반응이 모두 출력된 뒤 말풍선을 누르면, Overlay+말풍선+버튼 패널 모두 닫고 대화를 완전히 종료합니다.
/// </summary>
public class InternalUIManager : MonoBehaviour
{
    public static InternalUIManager Instance { get; private set; }

    [Header("대화 오버레이 (Dim + 뒤로가기 버튼)")]
    public GameObject dialogueOverlay;   // Inspector에서 DialogueOverlay 연결

    [Header("말풍선 관련 UI (TextMesh Pro)")]
    public GameObject speechBubble;      // SpeechBubble 오브젝트
    public TextMeshProUGUI dialogueText; // SpeechBubble 안의 TextMeshProUGUI

    [Header("말자판 속도(한 글자씩 출력 간격)")]
    [Tooltip("초 단위")]
    public float typingSpeed = 0.05f;

    [Header("플레이어 선택지 패널")]
    public GameObject responsePanel;     // ResponsePanel (Empty GameObject)
    public Button responseButton1;       // ResponseButton1 (Button)
    public Button responseButton2;       // ResponseButton2 (Button)
    public Button responseButton3;       // ResponseButton3 (Button)
    public TextMeshProUGUI responseText1; // ResponseButton1 아래 TextMeshProUGUI
    public TextMeshProUGUI responseText2; // ResponseButton2 아래 TextMeshProUGUI
    public TextMeshProUGUI responseText3; // ResponseButton3 아래 TextMeshProUGUI

    // ▶ UIManager 내부에 하드코딩된 “플레이어 응답” 3개
    private string[] playerChoices = new string[]
    {
        "물론입니다! 이 임무를 맡겨 주셔서 정말 영광이에요. 언제든 말씀만 해 주시면 무조건 도와드릴게요!",
        "와, 이런 거라면 저 완전 환영이에요! 부탁하신 거 신나게 척척 해결해 드릴게요, 맡겨만 주세요!",
        "그래, 어차피 내가 아니면 해결 못 할 일이지. 네 기대 따윈 필요 없으니까, 내 방식대로 처리한다. 방해만 하지 마."
    };

    // ▶ UIManager 내부에 하드코딩된 “NPC 후속 반응” 3개 (플레이어 선택지 각각에 대응)
    private string[] npcFollowUps = new string[]
    {
        "흔쾌히 수락해주셔서 감사합니다",
        "아주 밝은분 이시군요. 부탁드리겠습니다",
        "하하 정말 품질이 떨어지는 분이시군요"
    };

    // 현재 대화 중인 NPCController 참조 (NPC 초기 대화만 담당)
    private NPCController activeNPC;

    // 타이핑 중인 코루틴 참조
    private Coroutine typingCoroutine;

    // 현재 한 글자씩 타이핑할 “전체 문장”
    private string currentFullText = "";

    void Awake()
    {
        // 1) 싱글톤 초기화
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // 2) 초기 상태: Overlay, 말풍선, 버튼 패널 모두 비활성화
        if (dialogueOverlay != null) dialogueOverlay.SetActive(false);
        if (speechBubble != null) speechBubble.SetActive(false);
        if (responsePanel != null) responsePanel.SetActive(false);
    }

    /// <summary>
    /// NPCController가 “대화 시작” 요청 시 호출합니다.
    /// Overlay + 말풍선을 켜고, activeNPC를 저장합니다.
    /// </summary>
    public void StartDialogue(NPCController npc)
    {
        activeNPC = npc;

        if (dialogueOverlay != null) dialogueOverlay.SetActive(true);
        if (speechBubble != null) speechBubble.SetActive(true);
    }

    /// <summary>
    /// NPCController가 “ShowText(문장)”을 요청할 때 호출됩니다.
    /// 이 메서드는 한 문장을 한 글자씩 타이핑해서 보여 줍니다.
    /// </summary>
    public void ShowText(string text)
    {
        if (dialogueText == null) return;

        // 1) 진행 중인 코루틴이 있으면 중단
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        // 2) 새 문장을 currentFullText에 저장 후 한 글자씩 출력
        currentFullText = text;
        dialogueText.text = "";
        typingCoroutine = StartCoroutine(TypeTextRoutine(text));
    }

    /// <summary>
    /// 플레이어가 NPC 대사를 모두 듣고 나면(AdvanceDialogue 내부에서 호출),
    /// UIManager 내부에 하드코딩된 “플레이어 응답 3개” 버튼을 띄웁니다.
    /// (이때 반드시 activeNPC를 null로 만들어 더 이상의 AdvanceDialogue 호출을 막습니다)
    /// </summary>
    public void ShowPlayerChoices()
    {
        if (responsePanel == null
            || responseButton1 == null || responseButton2 == null || responseButton3 == null
            || responseText1 == null || responseText2 == null || responseText3 == null)
        {
            Debug.LogWarning("[InternalUIManager] ShowPlayerChoices: 버튼 또는 텍스트 참조가 누락되었습니다.");
            return;
        }

        // 1) NPCController 호출을 막기 위해 activeNPC를 null 처리
        activeNPC = null;

        // 2) 버튼 텍스트를 playerChoices 배열로 세팅
        responseText1.text = playerChoices[0];
        responseText2.text = playerChoices[1];
        responseText3.text = playerChoices[2];

        // 3) 기존 클릭 리스너 모두 제거
        responseButton1.onClick.RemoveAllListeners();
        responseButton2.onClick.RemoveAllListeners();
        responseButton3.onClick.RemoveAllListeners();

        // 4) 각 버튼 클릭 시 OnPlayerSelected(index) 호출하도록 연결
        responseButton1.onClick.AddListener(() => OnPlayerSelected(0));
        responseButton2.onClick.AddListener(() => OnPlayerSelected(1));
        responseButton3.onClick.AddListener(() => OnPlayerSelected(2));

        // 5) 버튼 패널 활성화
        responsePanel.SetActive(true);
    }

    /// <summary>
    /// 플레이어 선택지 버튼 클릭 시 호출되는 콜백(index: 0,1,2).
    /// 1) 버튼 패널을 숨기고,
    /// 2) 곧바로 NPC 후속 반응을 텍스트로 출력합니다.
    /// </summary>
    private void OnPlayerSelected(int index)
    {
        // (A) 버튼 패널 숨기기, 리스너 정리
        HidePlayerChoices();

        // (B) NPC 후속 반응( npcFollowUps[index] ) 한 글자씩 타이핑
        ShowText(npcFollowUps[index]);
    }

    /// <summary>
    /// 플레이어 선택지 버튼 패널을 숨깁니다.
    /// </summary>
    public void HidePlayerChoices()
    {
        if (responsePanel != null)
            responsePanel.SetActive(false);

        if (responseButton1 != null) responseButton1.onClick.RemoveAllListeners();
        if (responseButton2 != null) responseButton2.onClick.RemoveAllListeners();
        if (responseButton3 != null) responseButton3.onClick.RemoveAllListeners();
    }

    /// <summary>
    /// 말풍선 위를 클릭할 때마다 호출해야 할 메서드입니다.
    /// 1) 타이핑 중이면 즉시 문장을 전부 완성하고,
    /// 2) 타이핑이 끝난 상태이면서 activeNPC != null이면 NPCController.AdvanceDialogue(),
    /// 3) 그 외(activeNPC == null이고 더 이상 NPC 대화가 없으면) => 대화 종료(HideOverlay).
    /// </summary>
    public void OnDialogueClicked()
    {
        // 1) 타이핑 중이면 즉시 완료
        bool wasTyping = FinishTypingImmediately();
        if (wasTyping) return;

        // 2) 타이핑이 끝났고, activeNPC가 남아 있으면(초기 NPC 대화 단계)
        if (activeNPC != null)
        {
            activeNPC.AdvanceDialogue();
            return;
        }

        // 3) activeNPC가 null인 경우 => NPC 후속 반응 중이거나, 
        //    플레이어 응답 선택 후 NPC 후속 반응이 끝난 상태 → 대화 종료
        HideOverlay();
    }

    /// <summary>
    /// 출력 중인 문장을 즉시 완성시키고 true를 반환.
    /// 이미 타이핑이 끝난 상태라면 false를 반환합니다.
    /// </summary>
    public bool FinishTypingImmediately()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
            if (dialogueText != null)
                dialogueText.text = currentFullText;
            return true;
        }
        return false;
    }

    /// <summary>
    /// 대화를 완전히 종료할 때 호출합니다.
    /// 말풍선, Overlay, 그리고 응답 버튼까지 모두 숨깁니다.
    /// </summary>
    public void HideOverlay()
    {
        // 진행 중인 타이핑이 있으면 멈춤
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        // 말풍선과 Overlay 숨기기
        if (speechBubble != null) speechBubble.SetActive(false);
        if (dialogueOverlay != null) dialogueOverlay.SetActive(false);

        // 응답 버튼 패널도 함께 숨기기
        HidePlayerChoices();

        // activeNPC는 이미 null 처리되었으므로 별도 처리 필요 없음
    }

    /// <summary>
    /// 한 글자씩 텍스트를 출력하는 코루틴
    /// </summary>
    private IEnumerator TypeTextRoutine(string message)
    {
        if (dialogueText == null)
            yield break;

        dialogueText.text = "";
        foreach (char c in message)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
        typingCoroutine = null;
    }
}
