using UnityEngine;
using System.Linq;

public class QuestController : MonoBehaviour
{
    [Header("퀘스트 로그 패널 & 목록 프리팹")]
    [SerializeField] private GameObject questLogPanel;    // Inspector에서 할당
    [SerializeField] private Transform contentParent;     // ScrollView → Content
    [SerializeField] private GameObject questEntryPrefab; // QuestEntryUI 프리팹

    void Awake()
    {
        // 시작 시엔 무조건 숨겨두기
        questLogPanel.SetActive(false);
    }

    // UIController.ShowPanel(...) 에 의해 패널이 SetActive(true) 되면 자동 호출됩니다
    void OnEnable()
    {
        // 1) 이전에 뿌린 항목들 모두 지우기
        foreach (Transform child in contentParent)
            Destroy(child.gameObject);

        // 2) PlayerData의 진행 중인 퀘스트 가져오기
        var quests = PlayerDataManager.Instance.playerData.activeQuests;
        if (quests == null) return;

        // 3) Prefab 인스턴스화 및 초기화
        foreach (var q in quests)
        {
            var go = Instantiate(questEntryPrefab, contentParent);
            var ui = go.GetComponent<QuestEntryUI>();
            ui.Initialize(q);
        }

        // 4) 패널 켜기
        questLogPanel.SetActive(true);

    }

    // 뒤로가기 버튼 등으로 패널을 끌 때 자동 호출
    void OnDisable()
    {
        //questLogPanel.SetActive(false);
    }
}
