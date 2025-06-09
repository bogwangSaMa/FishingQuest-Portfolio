using UnityEngine;

public class GlobalManager : MonoBehaviour
{
    public static GlobalManager Instance;

    public GameObject globalUIPrefab;
    private GameObject globalUIInstance;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 전역 UI 생성
        globalUIInstance = Instantiate(globalUIPrefab);
        DontDestroyOnLoad(globalUIInstance);
        globalUIInstance.SetActive(false); // 처음엔 비활성화 (타이틀씬이니까)

    }

    public void ToggleGlobalUI(bool isOn)
    {
        if (globalUIInstance != null)
            globalUIInstance.SetActive(isOn);
    }
}