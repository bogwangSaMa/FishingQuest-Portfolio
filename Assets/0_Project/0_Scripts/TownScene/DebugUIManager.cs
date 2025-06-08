using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 디버그 전용 UI와 로직.
/// 테스트 중에만 DebugPanel을 켜두면,
/// NPC 대사 리셋, 응답 리롤, 호감도 조절 기능을 제공합니다.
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
        // 버튼 리스너 등록 (activeNPC 셋팅 후에만 동작)
        resetDialogueButton.onClick.AddListener(() => activeNPC?.ResetDialogue());
        rerollButton.onClick.AddListener(() => InternalUIManager.Instance.ShowPlayerChoices());
        plus10.onClick.AddListener(() => activeNPC?.AdjustAffinity(+10));
        plus100.onClick.AddListener(() => activeNPC?.AdjustAffinity(+100));
        plus1000.onClick.AddListener(() => activeNPC?.AdjustAffinity(+1000));
        minus10.onClick.AddListener(() => activeNPC?.AdjustAffinity(-10));
        minus100.onClick.AddListener(() => activeNPC?.AdjustAffinity(-100));
        minus1000.onClick.AddListener(() => activeNPC?.AdjustAffinity(-1000));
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
}
