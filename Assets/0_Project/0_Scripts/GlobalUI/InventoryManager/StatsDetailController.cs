using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Text;
using TMPro;
using System;

public class StatsDetailController : MonoBehaviour
{
    [Header("패널 & 버튼 참조")]
    [Tooltip("레벨/이름/전투력 패널 전체(누르면 토글됩니다)")]
    [SerializeField] private GameObject summaryPanel;       // 변경: Button → GameObject
    [Tooltip("오른쪽에서 슬라이드 인할 상세 스탯 페이지의 RectTransform")]
    [SerializeField] private RectTransform detailPanel;
    [Tooltip("상세 스텟 페이지 내용")]
    [SerializeField] private TMP_Text detailText;
    [Tooltip("상세 페이지 안의 X(닫기) 버튼")]
    [SerializeField] private Button closeButton;

    [Header("애니메이션")]
    [SerializeField] private Vector2 openPosition;
    [SerializeField] private Vector2 closedPosition;
    [SerializeField] private float duration = 0.25f;

    private Button summaryButton;
    private Coroutine anim;
    public static StatsDetailController Instance { get; private set; }
    public bool IsOpen => detailPanel.gameObject.activeSelf;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // summaryPanel 전체를 클릭 영역으로 만들기
        summaryButton = summaryPanel.GetComponent<Button>();
        if (summaryButton == null)
            summaryButton = summaryPanel.AddComponent<Button>();
        var img = summaryPanel.GetComponent<Image>();
        if (img == null)
            img = summaryPanel.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0); // 투명 백그라운드로 클릭만 받게

        // 클릭 시 토글
        summaryButton.onClick.RemoveAllListeners();
        summaryButton.onClick.AddListener(ToggleDetail);

        // 닫기 버튼
        closeButton.onClick.RemoveAllListeners();
        closeButton.onClick.AddListener(HideDetail);

        // 초기 숨김
        detailPanel.anchoredPosition = closedPosition;
        detailPanel.gameObject.SetActive(false);

        // 장착 변화에 따른 상세 스탯 갱신 구독
        PlayerDataManager.Instance.OnStatsChanged += OnStatsChanged;
    }

    void OnDestroy()
    {
        if (PlayerDataManager.Instance != null)
            PlayerDataManager.Instance.OnStatsChanged -= OnStatsChanged;
    }

    private void OnStatsChanged()
    {
        // 상세 패널이 열려 있을 때만 갱신
        if (detailPanel.gameObject.activeSelf)
            RefreshDetail();
    }

public void ToggleDetail()
    {
        if (detailPanel.gameObject.activeSelf)
            HideDetail();
        else
            ShowDetail();
    }

    public void ShowDetail()
    {
        RefreshDetail();
        detailPanel.gameObject.SetActive(true);
        if (anim != null) StopCoroutine(anim);
        anim = StartCoroutine(AnimatePanel(detailPanel.anchoredPosition, openPosition));
    }

    public void HideDetail()
    {
        if (anim != null) StopCoroutine(anim);
        anim = StartCoroutine(HideRoutine());
    }

    private IEnumerator HideRoutine()
    {
        yield return AnimatePanel(detailPanel.anchoredPosition, closedPosition);
        detailPanel.gameObject.SetActive(false);
    }

    private IEnumerator AnimatePanel(Vector2 from, Vector2 to)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            detailPanel.anchoredPosition = Vector2.Lerp(from, to, t / duration);
            yield return null;
        }
        detailPanel.anchoredPosition = to;
    }

    private void RefreshDetail()
    {
        var pd = PlayerDataManager.Instance.playerData;
        var pc = PlayerController.Instance;
        var sb = new StringBuilder();

        // 1) 닉네임·레벨·Exp
        sb.AppendLine($"[Name] > {pd.nickname}");
        sb.AppendLine($"[Level] > {pd.level}");
        sb.AppendLine($"[Exp] > {pd.exp:F0}");
        sb.AppendLine();

        // 2) 각 스탯
        foreach (StatType type in Enum.GetValues(typeof(StatType)))
        {
            sb.AppendLine($"[{type}]");

            bool isPercentOnly =
                type == StatType.DMG ||
                type == StatType.CRIT ||
                type == StatType.CRIT_DMG ||
                type == StatType.RARE_C ||
                type == StatType.BIG_C;

            if (isPercentOnly)
            {
                // 퍼센트 전용 스탯
                float pct = pc.GetPercent(type);
                sb.AppendLine($"> {pct:F1}%");
            }
            else
            {
                // flat + percent 스탯
                float flat = pc.GetFlat(type);
                float pct = pc.GetPercent(type);
                if (pct != 0f)
                    sb.AppendLine($"> {flat:F0} (+{pct:F0}%)");
                else
                    sb.AppendLine($"> {flat:F0}");
            }
        }
        sb.AppendLine();

        // 3) 최종 데미지
        sb.AppendLine("[FinalDamage]");
        sb.AppendLine($"> {pc.GetTotalDamage():F0}");

        // 4) 총 전투력
        sb.AppendLine("[TotalPower]");
        sb.AppendLine($"> {pc.GetTotalPower():F0}");

        detailText.text = sb.ToString();
    }

    /// <summary>
    /// 애니메이션 없이 즉시 디테일 패널을 닫고 위치를 리셋합니다.
    /// </summary>
    public void ResetDetailImmediate()
    {
        // 코루틴 돌고 있으면 꺼버리고
        StopAllCoroutines();
        // 패널 비활성화
        detailPanel.gameObject.SetActive(false);
        // 위치 복원
        detailPanel.anchoredPosition = closedPosition;
    }

    /// <summary>외부에서 강제 갱신할 때 호출</summary>
    public void RefreshDetailPublic()
    {
        if (IsOpen) RefreshDetail();
    }
}
