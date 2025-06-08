using UnityEngine;
using UnityEngine.UI;
using System;

/// <summary>
/// UIController는 "UIs" 최상단 오브젝트에 붙여,
/// 아이콘 버튼 클릭 시 해당 패널을 표시하고 글로벌 UI를 숨깁니다.
/// 각 패널의 backButton 클릭 시 패널을 닫고 글로벌 UI를 다시 표시합니다.
/// </summary>
public class UIController : MonoBehaviour
{
    [Serializable]
    public class UIMapping
    {
        [Tooltip("메인 화면의 아이콘 버튼 (Inventory, Pet, Quest, Menu)")]
        public Button iconButton;
        [Tooltip("버튼 클릭 시 활성화할 패널")]
        public GameObject panel;
        [Tooltip("패널 내 뒤로가기(X) 버튼 (패널 닫기용)")]
        public Button backButton;
    }

    [Header("아이콘 ↔ 패널 매핑 (4개)")]
    public UIMapping[] uiMappings = new UIMapping[4];

    [Header("글로벌 UI (아이콘 모음)")]
    [Tooltip("아이콘 버튼들이 포함된 최상위 UI 오브젝트")]
    public GameObject globalUI;

    void Start()
    {
        // 초기 상태: 글로벌 UI 보이고, 모든 패널 숨김
        if (globalUI != null)
            globalUI.SetActive(true);
        foreach (var m in uiMappings)
        {
            if (m.panel != null)
                m.panel.SetActive(false);

            // 아이콘 버튼 클릭 시 패널 표시
            if (m.iconButton != null)
            {
                var targetPanel = m.panel;
                m.iconButton.onClick.AddListener(() => ShowPanel(targetPanel));
            }

            // 패널 내 뒤로가기 버튼 클릭 시 패널 숨기고 글로벌 UI 표시
            if (m.backButton != null)
            {
                var targetPanel = m.panel;
                m.backButton.onClick.AddListener(() => HidePanel(targetPanel));
            }
        }
    }

    /// <summary>
    /// 지정된 패널만 보이도록 설정, 글로벌 UI는 숨김
    /// </summary>
    private void ShowPanel(GameObject panel)
    {
        // 글로벌 UI 숨기기
        if (globalUI != null)
            globalUI.SetActive(false);

        // 모든 패널 숨김
        foreach (var m in uiMappings)
            if (m.panel != null)
                m.panel.SetActive(false);

        // 선택된 패널만 보이기
        if (panel != null)
            panel.SetActive(true);
    }

    /// <summary>
    /// 지정된 패널을 숨기고 글로벌 UI를 다시 표시
    /// </summary>
    private void HidePanel(GameObject panel)
    {
        // 해당 패널 숨김
        if (panel != null)
            panel.SetActive(false);

        // 글로벌 UI 보이기
        if (globalUI != null)
            globalUI.SetActive(true);
    }
}
