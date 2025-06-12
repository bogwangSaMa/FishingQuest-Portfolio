using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 디버그 전용 UI와 로직.
/// 테스트 중에만 DebugPanel을 켜두면,
/// NPC 대사 재생성, 응답 리롤 기능을 제공합니다.
/// </summary>
public class DebugUIManager : MonoBehaviour
{
    public static DebugUIManager Instance { get; private set; }

    [Header("디버그 패널 전체")]
    public GameObject panel;

    [Header("디버그 버튼")]
    public Button resetDialogueButton;
    public Button rerollButton;
    public Button plus10, plus100, plus1000;
    public Button minus10, minus100, minus1000;

    // 현재 테스트 중인 NPC
    private NPCController activeNPC;

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    void Start()
    {
        // 대사 재생성
        resetDialogueButton.onClick.AddListener(() => {
            if (activeNPC == null) return;
            // 대사 풀 새로 생성
            activeNPC.GenerateDialogue();
            // UI 다시 열기
            InternalUIManager.Instance.StartDialogue(activeNPC);
            // 첫 줄부터 보여주기
            InternalUIManager.Instance.ShowText(activeNPC.GetCurrentLine());
        });

        // 플레이어 선택지 리롤
        rerollButton.onClick.AddListener(() => {
            if (activeNPC == null) return;
            InternalUIManager.Instance.ShowPlayerChoices();
        });

        // Affinity 조절 기능 제거
        plus10.onClick.AddListener(() => Adjust(10));
        plus100.onClick.AddListener(() => Adjust(100));
        plus1000.onClick.AddListener(() => Adjust(1000));
        minus10.onClick.AddListener(() => Adjust(-10));
        minus100.onClick.AddListener(() => Adjust(-100));
        minus1000.onClick.AddListener(() => Adjust(-1000));
    }

    /// <summary>
    /// 디버그 패널을 켤 때 호출하세요.
    /// </summary>
    public void Show(NPCController npc)
    {
        activeNPC = npc;
        panel.SetActive(true);
    }

    /// <summary>
    /// 대화가 끝났을 때 호출하세요.
    /// </summary>
    public void Hide()
    {
        panel.SetActive(false);
        activeNPC = null;
    }

    void Adjust(int delta)
    {
        if (activeNPC == null) return;
        activeNPC.AdjustAffinity(delta);
    }


}
