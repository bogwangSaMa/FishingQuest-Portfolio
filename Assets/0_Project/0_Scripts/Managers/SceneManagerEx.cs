using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerEx : MonoBehaviour
{
    public static SceneManagerEx Instance { get; private set; }
    public static string NextSceneName;

    // 전역으로 사용할 DB 데이터
    public SpotInfoDatabase spotInfoDB;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // DB 데이터 전역 로드
            if (spotInfoDB == null)
            {
                spotInfoDB = Resources.Load<SpotInfoDatabase>("Data/SpotInfoData");
                if (spotInfoDB == null)
                    Debug.LogError("[SceneManagerEx] SpotInfoDatabase를 불러오지 못했습니다.");
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LoadScene(string sceneName)
    {
        NextSceneName = sceneName;
        SceneManager.LoadScene("LoadingScene"); // 로딩 씬으로 먼저 이동
    }
}