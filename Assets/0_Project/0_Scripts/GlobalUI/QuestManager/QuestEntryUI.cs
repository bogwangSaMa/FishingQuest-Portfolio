using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class QuestEntryUI : MonoBehaviour
{
    [Header("기본 UI")]
    public Image icon;                   // (1) 아이콘: 빈칸으로 놔두고 나중에 세팅
    public TextMeshProUGUI mainText;     // (2) NPC 이름
    public TextMeshProUGUI subText;      // (3) 퀘스트 ID

    [Header("진행도 바")]
    public Image sliderFill;             // (4) 채워진 부분
    public TextMeshProUGUI progressText; // (5) “X / Y”

    [Header("보상 슬롯 (최대 4개)")]
    public Image[] rewardIcons;          // Inspector에서 길이 4로 설정
    public TextMeshProUGUI[] rewardCounts;// Inspector에서 길이 4로 설정

    private PlayerQuestData questData;

    /// <summary>
    /// PlayerQuestData로부터 UI를 갱신합니다.
    /// </summary>
    public void Initialize(PlayerQuestData q)
    {
        // 0) 필수 참조 방어
        if (mainText == null || subText == null ||
            sliderFill == null || progressText == null ||
            rewardIcons == null || rewardCounts == null ||
            rewardIcons.Length != rewardCounts.Length)
        {
            Debug.LogError("[QuestEntryUI] Inspector 참조가 누락되었습니다!");
            return;
        }
        if (q.requirements == null || q.requirements.Count == 0)
        {
            Debug.LogError($"[QuestEntryUI] requirements가 비어있습니다! questId={q.questId}");
            return;
        }
        var btn = GetComponent<Button>();
        if (btn == null)
        {
            Debug.LogError("[QuestEntryUI] Button 컴포넌트가 없습니다!");
            return;
        }
        questData = q;

        // 1) NPC 이름 / 퀘스트 ID
        mainText.text = q.providerNpcId;
        subText.text = q.questId;

        // 2) 진행도 막대 (첫 번째 요구만 표시)
        var req = q.requirements.First();
        float fill = req.requiredQuantity > 0
            ? (float)req.currentQuantity / req.requiredQuantity
            : 0f;
        sliderFill.fillAmount = Mathf.Clamp01(fill);
        progressText.text = $"{req.currentQuantity} / {req.requiredQuantity}";

        // 3) 보상 슬롯 세팅
        //    여기서는 단일 보상만 가정합니다.
        int rewardAmount = q.reward.amount;
        // Sprite rewardIconSprite = ... // 필요시 아이콘 스프라이트 할당

        for (int i = 0; i < rewardIcons.Length; i++)
        {
            bool useSlot = (i == 0);
            rewardIcons[i].gameObject.SetActive(useSlot);
            rewardCounts[i].gameObject.SetActive(useSlot);
            if (useSlot)
            {
                // rewardIcons[i].sprite = rewardIconSprite;
                rewardCounts[i].text = rewardAmount.ToString();
            }
        }

        // 4) 클릭 리스너
        //var btn = GetComponent<Button>();
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        // 퀘스트 상세창 띄우기
        //QuestDetailPopup.Instance.Show(questData);
    }
}
