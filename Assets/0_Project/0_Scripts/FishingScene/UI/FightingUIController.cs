using UnityEngine;

public class FightingUIController : MonoBehaviour
{
    [SerializeField] private GameObject rootPanel;
    [SerializeField] private GameObject tensionUI;        // 새로 옮긴 오브젝트
    [Header("Sub UI Controllers")]
    [SerializeField] private FishStatusUIController fishStatusUIController;

    public void Show()
    {
        rootPanel.SetActive(true);
        tensionUI.SetActive(true);
        fishStatusUIController.Show();
    }

    public void Hide()
    {
        rootPanel.SetActive(false);
        tensionUI.SetActive(false);
        fishStatusUIController.Hide();
    }

    public void UpdateFishHP(float current, float max)
    {
        fishStatusUIController.UpdateFishHP(current, max);
    }

    public void ResetUI()
    {
        // 하위 컨트롤러들에게 초기화 지시
        Hide();
    }
}
