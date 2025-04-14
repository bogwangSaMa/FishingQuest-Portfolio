using UnityEngine;

public class CampSceneManager : MonoBehaviour
{
    public GameObject equipmentCraftUI;
    public GameObject petSummonUI;
    public GameObject aquariumUI;
    public GameObject mapUI;

    private GameObject currentOpenUI;

    public void Start()
    {
        FadeController.Instance.FadeIn(0.5f);
    }

    // UI 열기
    public void OpenUI(GameObject ui)
    {
        
        GlobalManager.Instance?.ToggleGlobalUI(false);
        // 이미 열린 UI가 있으면 닫기
        if (currentOpenUI != null && currentOpenUI != ui)
            CloseCurrentUI();

        // 새 UI 설정 및 초기화
        currentOpenUI = ui;
        currentOpenUI.SetActive(true); // 이건 그냥 보장 차원, 혹시 비활성화된 상태였을 수 있으니까

        if (currentOpenUI.TryGetComponent(out IResettableUI resettable))
            resettable.Init(); // 열릴 때 초기화
    }

    // 현재 열려있는 UI 닫기
    public void CloseCurrentUI()
    {
        GlobalManager.Instance?.ToggleGlobalUI(true);
        if (currentOpenUI == null) return;

        if (currentOpenUI.TryGetComponent(out IResettableUI resettable))
            resettable.Reset(); // 닫히기 전 초기화 (별도로 분리)

        currentOpenUI.SetActive(false);
        currentOpenUI = null;
    }

    // 뒤로가기 버튼에서 호출되는 함수
    public void OnBackButtonPressed()
    {
        CloseCurrentUI();
    }
}
