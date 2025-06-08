using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CraftingManager : MonoBehaviour
{
    public static CraftingManager Instance { get; private set; }

    // 인스펙터에서 확인용으로도 볼 수 있게 public
    [Header("제작 가능한 EquipmentSO 리스트 (자동 로드)")]
    public List<EquipmentSO> craftableItems = new List<EquipmentSO>();

    // 제작 완료 시 구독할 이벤트
    public event Action<EquipmentSO> OnCraftCompleted;

    private void Awake()
    {
        // 싱글톤 구현
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Resources에서 로드
        InitializeRecipes();
    }

    private void InitializeRecipes()
    {
        // Item/Equipment 폴더에서 모든 EquipmentSO 중 isCraftable == true만
        craftableItems = Resources
            .LoadAll<EquipmentSO>("Items/Equipments")
            .Where(eq => eq.isCraftable)
            .ToList();
    }

    /// <summary>
    /// 해당 EquipmentSO를 제작할 수 있는지 검사
    /// </summary>
    public bool CanCraft(EquipmentSO eq)
    {
        if (!eq.isCraftable) return false;
        foreach (var mat in eq.recipe)
        {
            int owned = InventoryManager.Instance.GetItemCount(mat.material.id);
            if (owned < mat.requiredCount)
                return false;
        }
        return true;
    }

    /// <summary>
    /// 제작 실행: 재료 차감 → 아이템 추가 → 이벤트 호출
    /// </summary>
    public void Craft(EquipmentSO eq)
    {
        if (!CanCraft(eq))
            throw new InvalidOperationException($"[{eq.displayName}] 제작 불가: 재료가 부족합니다.");

        // 재료 차감
        foreach (var mat in eq.recipe)
            InventoryManager.Instance.RemoveItem(mat.material.id, mat.requiredCount);

        // 아이템 추가
        InventoryManager.Instance.AddItem(eq.id, 1);

        // 제작 완료 알림
        OnCraftCompleted?.Invoke(eq);
    }
}
