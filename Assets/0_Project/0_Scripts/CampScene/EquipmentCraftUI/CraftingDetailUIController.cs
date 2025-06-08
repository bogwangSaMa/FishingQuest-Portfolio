// CraftingDetailUIController.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CraftingDetailUIController : MonoBehaviour
{
    [Header("UI 레퍼런스")]
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private Image frameImage;
    [SerializeField] private Image iconImage;

    [Header("재료 리스트")]
    [SerializeField] private Transform materialParent;
    [SerializeField] private GameObject materialSlotPrefab;

    [Header("버튼")]
    [SerializeField] private Button craftButton;

    [Header("Rarity별 Frame Sprites")]
    [SerializeField] private Sprite[] frameSprites;

    /// <summary>
    /// 상세 패널 내용 초기화 (UI Reset)
    /// </summary>
    public void ResetUI()
    {
        nameText.text = "";
        iconImage.sprite = null;
        frameImage.sprite = frameSprites.Length > 0 ? frameSprites[0] : null;

        foreach (Transform t in materialParent)
            Destroy(t.gameObject);

        craftButton.onClick.RemoveAllListeners();
        craftButton.interactable = false;
    }

    /// <summary>
    /// 슬롯 클릭 시 상세 패널 보이기·세팅
    /// </summary>
    public void Setup(EquipmentSO eq)
    {
        // 패널 활성화
        gameObject.SetActive(true);

        // 1. 이름
        nameText.text = eq.displayName;

        // 2. 테두리
        int idx = Mathf.Clamp((int)eq.rarity, 0, frameSprites.Length - 1);
        frameImage.sprite = frameSprites[idx];

        // 3. 아이콘
        iconImage.sprite = eq.icon;

        // 4. 재료 목록
        foreach (Transform t in materialParent)
            Destroy(t.gameObject);

        foreach (var mat in eq.recipe)
        {
            var go = Instantiate(materialSlotPrefab, materialParent);
            var slot = go.GetComponent<MaterialSlotUI>();
            int owned = InventoryManager.Instance.GetItemCount(mat.material.id);
            slot.Setup(mat.material.icon, owned, mat.requiredCount);
        }

        // 5. 제작 버튼 설정
        craftButton.onClick.RemoveAllListeners();
        craftButton.interactable = CraftingManager.Instance.CanCraft(eq);
        craftButton.onClick.AddListener(() =>
        {
            CraftingManager.Instance.Craft(eq);
            Setup(eq);  // 갱신
        });
    }
}
