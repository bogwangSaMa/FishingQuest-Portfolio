using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class GlobalUIManager : MonoBehaviour
{
    public static GlobalUIManager Instance { get; private set; }

    [Header("특정 씬에서 숨겨야 할 전역 UI 요소")]
    public GameObject campMoveButton;

    [Header("UI Animation Settings")]
    public RectTransform uiContainer;       // 전역 UI 전체를 포함하는 컨테이너 (캠프 버튼 제외)
    public RectTransform campMoveButtonRect;  // 캠프 버튼의 RectTransform
    public float slideDuration = 0.5f;        // 슬라이드 애니메이션 지속 시간
    public float uiSlideOffset = 200f;        // uiContainer가 위로 이동할 픽셀 수
    public float buttonSlideOffset = -200f;   // campMoveButton이 아래로 이동할 픽셀 수

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // campMoveButton에 Button 컴포넌트가 있는지 확인 후, 클릭 이벤트 리스너 등록
        if (campMoveButton != null)
        {
            Button btn = campMoveButton.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.AddListener(OnCampMoveButtonClicked);
            }
            else
            {
                Debug.LogWarning("campMoveButton에 Button 컴포넌트가 없습니다.");
            }
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        // 기존 HideGlobalUI 대신 OnFishingCycleStarted 이벤트에 구독
        FishingEventManager.OnFishingCycleStarted += HideGlobalUI;
        FishingEventManager.OnFishingCycleEnded += ShowGlobalUI;
        ApplySceneBasedVisibility();
    }

    void OnDisable()
    {
        FishingEventManager.OnFishingCycleStarted -= HideGlobalUI;
        FishingEventManager.OnFishingCycleEnded -= ShowGlobalUI;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }


    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplySceneBasedVisibility();
    }

    void ApplySceneBasedVisibility()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        if (campMoveButton == null)
        {
            Debug.LogWarning("campMoveButton이 할당되지 않았습니다.");
            return;
        }
        // CampScene인 경우 버튼 숨기고, 그렇지 않으면 표시
        campMoveButton.SetActive(currentScene != "CampScene");
    }

    // 기존 버튼 클릭 동작: 페이드 아웃 후 CampScene 전환
    void OnCampMoveButtonClicked()
    {
        if (FadeController.Instance != null)
        {
            FadeController.Instance.FadeOut(0.5f, () =>
            {
                SceneManagerEx.Instance.LoadScene("CampScene");
            });
        }
        else
        {
            SceneManagerEx.Instance.LoadScene("CampScene");
        }
    }

    // 전역 UI를 숨기는 함수
    public void HideGlobalUI()
    {
        Debug.Log("UI 다시 없애기");
        if (uiContainer != null)
        {
            StartCoroutine(SlideRectTransform(uiContainer, uiContainer.anchoredPosition, uiContainer.anchoredPosition + new Vector2(0, uiSlideOffset), slideDuration));
        }
        else
        {
            Debug.LogWarning("uiContainer가 할당되지 않았습니다.");
        }

        if (campMoveButtonRect != null)
        {
            StartCoroutine(SlideRectTransform(campMoveButtonRect, campMoveButtonRect.anchoredPosition, campMoveButtonRect.anchoredPosition + new Vector2(0, buttonSlideOffset), slideDuration));
        }
        else
        {
            Debug.LogWarning("campMoveButtonRect가 할당되지 않았습니다.");
        }
    }

    // 전역 UI를 다시 나타나게 하는 함수 (HideGlobalUI의 역순)
    public void ShowGlobalUI()
    {
        Debug.Log("UI 다시 생성");
        if (uiContainer != null)
        {
            // uiContainer가 위로 올라간 만큼 아래로 원래 위치로 이동
            StartCoroutine(SlideRectTransform(uiContainer, uiContainer.anchoredPosition, uiContainer.anchoredPosition - new Vector2(0, uiSlideOffset), slideDuration));
        }
        else
        {
            Debug.LogWarning("uiContainer가 할당되지 않았습니다.");
        }

        if (campMoveButtonRect != null)
        {
            // campMoveButtonRect가 아래로 내려간 만큼 위로 원래 위치로 이동
            StartCoroutine(SlideRectTransform(campMoveButtonRect, campMoveButtonRect.anchoredPosition, campMoveButtonRect.anchoredPosition - new Vector2(0, buttonSlideOffset), slideDuration));
        }
        else
        {
            Debug.LogWarning("campMoveButtonRect가 할당되지 않았습니다.");
        }
    }

    // RectTransform의 anchoredPosition을 부드럽게 변화시키는 코루틴 (슬라이드 애니메이션)
    private IEnumerator SlideRectTransform(RectTransform rect, Vector2 startPos, Vector2 targetPos, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            t = t * t * (3f - 2f * t); // SmoothStep easing
            rect.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            yield return null;
        }
        rect.anchoredPosition = targetPos;
    }
}
