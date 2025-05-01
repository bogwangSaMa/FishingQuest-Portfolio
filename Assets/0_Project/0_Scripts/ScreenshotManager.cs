using UnityEngine;
using System;
using System.IO;

public class ScreenshotManager : MonoBehaviour
{
    public static ScreenshotManager Instance { get; private set; }

    [Tooltip("스크린샷 해상도 배수. 1 = 현재 해상도, 2 = 2배, 4 = 4배 ...")]
    [Range(1, 4)]
    public int superSize = 1;

    [Tooltip("스크린샷을 저장할 폴더 경로. 빈 값이면 persistentDataPath 사용")]
    public string customFolder = "";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        // 예: F12 키를 누르면 스크린샷 찍기
        if (Input.GetKeyDown(KeyCode.F12))
        {
            CaptureScreenshot();
        }
    }

    /// <summary>
    /// 즉시 스크린샷을 찍어서 파일로 저장합니다.
    /// customFolder가 설정되어 있으면 그쪽을, 아니면 persistentDataPath를 사용합니다.
    /// </summary>
    public void CaptureScreenshot()
    {
        // 1) 타임스탬프 생성
        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string filename = $"screenshot_{timestamp}.png";

        // 2) 폴더 결정
        string folderPath = string.IsNullOrEmpty(customFolder)
            ? Application.persistentDataPath
            : customFolder;

        // 절대 경로가 아닐 경우 persistentDataPath 기준으로 해석
        if (!Path.IsPathRooted(folderPath))
            folderPath = Path.Combine(Application.persistentDataPath, folderPath);

        // 3) 폴더가 없으면 생성
        try
        {
            Directory.CreateDirectory(folderPath);
        }
        catch (Exception e)
        {
            Debug.LogError($"스크린샷 폴더 생성 실패: {e.Message}");
            // 실패 시 fallback
            folderPath = Application.persistentDataPath;
        }

        // 4) 전체 경로 조합
        string fullPath = Path.Combine(folderPath, filename);

        // 5) 스크린샷 찍기
        ScreenCapture.CaptureScreenshot(fullPath, superSize);

        Debug.Log($"[ScreenshotManager] Saved screenshot: {fullPath}");
    }

    // UI 버튼용
    public void OnScreenshotButtonPressed() => CaptureScreenshot();
}
