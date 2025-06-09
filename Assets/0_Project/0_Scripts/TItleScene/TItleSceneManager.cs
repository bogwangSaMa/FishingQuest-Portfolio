using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TitleSceneManager : MonoBehaviour
{
    [Header("UI 참조")]
    public Image loadingBarFill;
    public Text loadingText;
    public GameObject touchBlocker;

    bool isReadyToStart = false;

    void Start()
    {
        Application.targetFrameRate = 60;
        StartCoroutine(LoadResources());
    }

    IEnumerator LoadResources()
    {
        float progress = 0f;
        while (progress < 1f)
        {
            progress += Time.deltaTime * 0.4f;
            loadingBarFill.fillAmount = progress;
            loadingText.text = $"Loading... {Mathf.FloorToInt(progress * 100)}%";
            yield return null;
        }

        isReadyToStart = true;
        loadingText.text = "Touch to Start";
        touchBlocker.SetActive(false);
    }

    void Update()
    {
        if (!isReadyToStart) return;

        // 마우스 클릭 **또는** 첫 번째 터치만 감지
        bool clicked =
            Input.GetMouseButtonDown(0) ||
            (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began);

        if (clicked)
            GetComponent<TitleUI>().OnStartGame();
    }
}
