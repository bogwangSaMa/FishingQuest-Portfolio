using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TitleSceneManager : MonoBehaviour
{
    [Header("UI 참조")]
    public Image loadingBarFill; // fillAmount 대상
    public Text loadingText;
    public GameObject touchBlocker;

    private bool isReadyToStart = false;

    void Start()
    {
        Application.targetFrameRate = 60;
        // 임시로 넣은거임. 로딩 없애려고.
        StartCoroutine(LoadResources());
        //isReadyToStart = true;
        //touchBlocker.SetActive(false); // 클릭 허용
    }

    IEnumerator LoadResources()
    {
        float progress = 0f;

        while (progress < 1f)
        {
            progress += Time.deltaTime * 0.4f; // 로딩 속도 조절
            loadingBarFill.fillAmount = progress;

            int percent = Mathf.FloorToInt(progress * 100);
            loadingText.text = $"Loading... {percent}%";

            yield return null;
        }

        isReadyToStart = true;
        loadingText.text = $"Touch to Start";
        touchBlocker.SetActive(false); // 클릭 허용
    }

    void Update()
    {
        if (!isReadyToStart) return;

#if UNITY_EDITOR
        // 에디터에서는 마우스로 테스트
        if (Input.GetMouseButtonDown(0))
        {
            GetComponent<TitleUI>().OnStartGame();
        }
#else
    // 모바일에서는 터치 입력으로
    if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
    {
        GetComponent<TitleUI>().OnStartGame();
    }
#endif
    }

}
