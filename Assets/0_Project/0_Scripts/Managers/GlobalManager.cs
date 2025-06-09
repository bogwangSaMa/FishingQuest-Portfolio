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


        var cam = GetComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        cam.cullingMask = 0;          // 아무것도 렌더하지 않음
        cam.depth = -100;       // LetterboxCamera 보다 먼저 실행
        cam.rect = new Rect(0, 0, 1, 1);  // 전체 화면

    }

    public void ToggleGlobalUI(bool isOn)
    {
        if (globalUIInstance != null)
            globalUIInstance.SetActive(isOn);
    }
}