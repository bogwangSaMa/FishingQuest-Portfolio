using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingController : MonoBehaviour
{
    // 삭제할 파일명들 (필요에 따라 추가)
    private readonly string[] filesToDelete = new string[]
    {
        "player_data.json",
        "NPC_marius_001.json"
    };

    /// <summary>
    /// 버튼에서 호출: JSON 삭제 후 초기 씬 로드
    /// </summary>
    public void OnClick_ResetGame()
    {
        DeleteSavedFiles();
        ReloadInitialScene();
    }

    private void DeleteSavedFiles()
    {
        string basePath = Application.persistentDataPath;

        foreach (var fileName in filesToDelete)
        {
            string fullPath = Path.Combine(basePath, fileName);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                Debug.Log($"삭제 완료: {fileName}");
            }
            else
            {
                Debug.Log($"파일 없음 (건너뜀): {fileName}");
            }
        }
    }

    private void ReloadInitialScene()
    {
        // 가장 처음 시작하는 씬의 이름 또는 인덱스를 지정
        SceneManager.LoadScene(0);  // 예: 0번 씬이 타이틀이라면
    }
}
