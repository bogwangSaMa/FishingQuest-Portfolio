using UnityEngine;

/// <summary>
/// NPCController는 오로지 “NPC의 초기 대사 3문장”만 소유하며,
/// InternalUIManager를 통해 대화 흐름(UI 및 플레이어 응답)을 관리합니다.
/// </summary>
public class NPCController : MonoBehaviour
{
    [Header("NPC 식별 (선택)")]
    public string npcID;

    // ▶ (1) NPC의 초기 대사 3개 하드코딩
    private string[] dialogueNPC = new string[]
    {
        "안녕하세요, 저는 이 집의 주인입니다.",
        "요즘은 송어가 많이 잡힌다고 하더군요",
        "송어 10마리만 잡아다주실 수 있으실까요?"
    };

    private int currentIndex = -1;
    private bool isDialogueActive = false;

    private void OnMouseDown()
    {
        // 플레이어가 NPC를 클릭(또는 터치)했을 때만 대화를 시작
        if (!isDialogueActive)
        {
            StartNPCDialogue();
        }
        // 이미 대화가 시작된 상태라면, 말풍선을 클릭해야 다음 단계로 진행됩니다.
    }

    /// <summary>
    /// NPC의 초기 대화 3문장을 순차적으로 타이핑하기 시작합니다.
    /// </summary>
    private void StartNPCDialogue()
    {
        if (InternalUIManager.Instance == null)
        {
            Debug.LogWarning("[NPCController] UIManager가 존재하지 않습니다.");
            return;
        }

        isDialogueActive = true;
        currentIndex = 0;

        // 1) UIManager에게 Overlay+말풍선을 켜 달라고 요청
        InternalUIManager.Instance.StartDialogue(this);

        // 2) 첫 번째 NPC 대사 타이핑 시작
        InternalUIManager.Instance.ShowText(dialogueNPC[currentIndex]);
    }

    /// <summary>
    /// 말풍선 클릭 시 호출되는 메서드입니다. 
    /// 대사가 끝난 상태라면 다음 문장(또는 플레이어 선택지 호출)로 이동합니다.
    /// </summary>
    public void AdvanceDialogue()
    {
        if (!isDialogueActive)
            return;

        currentIndex++;

        if (currentIndex < dialogueNPC.Length)
        {
            // 다음 NPC 대사 타이핑
            InternalUIManager.Instance.ShowText(dialogueNPC[currentIndex]);
        }
        else
        {
            // NPC 초기 대사가 모두 끝났으므로, “플레이어 선택지 3개”를 UIManager에게 요청
            // 이후 activeNPC는 UIManager에서 null 처리되므로, 
            // AdvanceDialogue는 더 이상 사용되지 않습니다.
            InternalUIManager.Instance.ShowPlayerChoices();
            isDialogueActive = false; // 추가: NPC 초기 대화 단계 종료
        }
    }
}
