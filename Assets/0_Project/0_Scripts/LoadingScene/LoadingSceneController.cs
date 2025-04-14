using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadingSceneController : MonoBehaviour
{
    void Start()
    {
        GlobalManager.Instance?.ToggleGlobalUI(false); // 로딩씬 진입 → 끔
        SceneManager.sceneLoaded += OnSceneLoaded;
        StartCoroutine(LoadNext());
    }

    IEnumerator LoadNext()
    {
        yield return new WaitForSeconds(1f); // 로딩 연출용 시간
        yield return SceneManager.LoadSceneAsync(SceneManagerEx.NextSceneName);
    }
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "LoadingScene" && scene.name != "TitleScene")
            GlobalManager.Instance?.ToggleGlobalUI(true);

        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

}