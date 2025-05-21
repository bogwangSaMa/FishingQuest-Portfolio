using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class PetManagerUI : MonoBehaviour
{
    [Header("탭 버튼들")]
    public List<PetTabButtonUI> tabButtons;

    [Header("펫 슬롯")]
    public RectTransform content;
    public GameObject petSlotPrefab;

    private FilterCategory _currentFilter = FilterCategory.All;

    void Start()
    {
        SelectTab(FilterCategory.All);
    }

    /// <summary>
    /// TabButtonUI.OnClicked() 에서 호출됨
    /// </summary>
    public void SelectTab(FilterCategory filter)
    {
        _currentFilter = filter;

        // 1) 탭 비주얼 전환
        foreach (var tb in tabButtons)
            tb.SetSelected(tb.category == filter);

        // 2) 리스트 갱신
        RefreshList();
    }

    public void RefreshList()
    {
        // 1) 기존 슬롯 모두 제거
        foreach (Transform t in content)
            Destroy(t.gameObject);

        // 2) JSON에서 가져온 원본 리스트 & 원본 인덱스 결합
        var rawList = PlayerDataManager.Instance.playerData.playerPets;
        var indexed = rawList
            .Select((pd, idx) => new { pd, idx });

        // 3) 필터링: All이 아니면 카테고리 일치하는 것만
        var filtered = indexed.Where(x =>
        {
            if (_currentFilter == FilterCategory.All)
                return true;
            if (!PlayerDataManager.Instance.petTemplates.TryGetValue(x.pd.petId, out var so))
                return false;
            return so.category.ToString() == _currentFilter.ToString();
        });

        // 4) 정렬: ★ 내림, 레벨 내림, 원본 인덱스 오름
        var sorted = filtered
            .OrderByDescending(x => x.pd.starCount)
            .ThenByDescending(x => x.pd.level)
            .ThenBy(x => x.idx)
            .Select(x => x.pd);

        // 5) UI 슬롯 인스턴스화 및 세팅
        foreach (var pd in sorted)
        {
            if (!PlayerDataManager.Instance.petTemplates.TryGetValue(pd.petId, out var so))
                continue;

            var slot = Instantiate(petSlotPrefab, content);
            var ui = slot.GetComponent<PetSlotUI>();
            ui.Setup(
                pd.petId,
                so.icon,
                pd.level,
                pd.starCount
            );
            slot.GetComponent<Button>()
            .onClick.AddListener(() => ShowDetail(pd.petId));
        }
    }


    private void ShowDetail(string petId)
    {
        // 상세 UI 로직…
    }
}
