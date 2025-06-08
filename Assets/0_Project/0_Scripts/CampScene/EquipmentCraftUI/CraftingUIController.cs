// CraftingUIController.cs
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CraftingUIController : MonoBehaviour, IResettableUI
{
    [Header("좌측 리스트")]
    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private Transform contentParent;

    [Header("우측 상세 패널")]
    [SerializeField] private CraftingDetailUIController detailUI;

    private List<EquipmentSO> craftableList;

    private void Awake()
    {
        // Resources/Item/Equipment 경로에 맞춰 조정
        craftableList = Resources
            .LoadAll<EquipmentSO>("Items/Equipments")
            .Where(e => e.isCraftable)
            .ToList();
    }

    private void Start()
    {
        PopulateList();
    }

    private void PopulateList()
    {
        foreach (Transform t in contentParent)
            Destroy(t.gameObject);

        foreach (var eq in craftableList)
        {
            var go = Instantiate(slotPrefab, contentParent);
            var slotUI = go.GetComponent<CraftingSlotUI>();
            slotUI.Setup(eq);

            slotUI.SlotButton.onClick.AddListener(() =>
            {
                detailUI.Setup(eq);
            });
        }
    }

    // IResettableUI 구현: OpenUI 시 호출
    public void Init()
    {
        detailUI.gameObject.SetActive(false);
        detailUI.ResetUI();
    }

    // IResettableUI 구현: CloseCurrentUI 시 호출
    public void Reset()
    {
        detailUI.gameObject.SetActive(false);
        detailUI.ResetUI();
    }
}
