using UnityEngine;

public class FightingUIController : MonoBehaviour
{
    [SerializeField] private GameObject rootPanel;

    [Header("Sub UI Controllers")]
    [SerializeField] private FishStatusUIController fishStatusUIController;

    public void Show()
    {
        rootPanel.SetActive(true);
        // UI 각각 초기화 시작
        fishStatusUIController.Show();   // 물고기 HP바 표시 (기능은 독립적)
    }

    public void Hide()
    {
        rootPanel.SetActive(false);
        fishStatusUIController.Hide();
    }

    public void UpdateFishHP(float current, float max)
    {
        // 이제 직접 fishHPBar를 다루지 않고, 담당 UI 컨트롤러로 위임
        fishStatusUIController.UpdateFishHP(current, max);
    }

    public void ResetUI()
    {
        // 하위 컨트롤러들에게 초기화 지시
    }
}
