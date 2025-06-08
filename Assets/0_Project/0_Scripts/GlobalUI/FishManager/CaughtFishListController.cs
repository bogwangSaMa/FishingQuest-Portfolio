// CaughtFishListController.cs
using UnityEngine;
using UnityEngine.UI;

public class CaughtFishListController : MonoBehaviour
{
    [Header("슬롯 프리팹 & 컨테이너")]
    [SerializeField] private GameObject fishSlotPrefab;
    [SerializeField] private Transform contentParent;

    [Header("레어도별 배경 스프라이트 (Common→Legendary)")]
    [SerializeField] private Sprite[] rarityBackgrounds;

    [Header("상세 UI 컨트롤러")]
    [SerializeField] private FishDetailUIController detailUIController;

    private void Start()
    {
        PopulateList();
    }

    private void OnEnable()
    {
        // 씬에 들어오거나 활성화될 때, 항상 최신 리스트 뿌리기
        PlayerDataManager.Instance.OnCaughtFishesChanged += PopulateList;
        PopulateList();
    }

    private void OnDisable()
    {
        PlayerDataManager.Instance.OnCaughtFishesChanged -= PopulateList;
    }

    public void PopulateList()
    {
        // 기존 슬롯 제거
        foreach (Transform child in contentParent)
            Destroy(child.gameObject);

        var caught = PlayerDataManager.Instance.playerData.caughtFishes;
        if (caught.Count == 0) return;

        foreach (var fishData in caught)
        {
            var so = FishManager.Instance.GetFishSOById(fishData.fishId);
            var slotGO = Instantiate(fishSlotPrefab, contentParent);
            var slot = slotGO.GetComponent<FishSlotUI>();

            slot.Setup(
                icon: so.sprite,
                rarity: so.rarity,
                bg: rarityBackgrounds[(int)so.rarity]
            );

            // 버튼 클릭 리스너
            var btn = slotGO.GetComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => detailUIController.ShowDetail(fishData));

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(
                contentParent.GetComponent<RectTransform>()
            );
        }
    }
}
