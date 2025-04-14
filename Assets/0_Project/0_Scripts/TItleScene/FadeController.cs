using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeController : MonoBehaviour
{
    public static FadeController Instance { get; private set; }
    public Image fadeImage; // 전체 화면을 덮는 페이드 이미지

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            // 초기 상태를 검은 화면(불투명)으로 설정할 수도 있습니다.
            Color c = fadeImage.color;
            c.a = 1f;
            fadeImage.color = c;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // FadeOut: 현재 씬이 사라지면서 검은 화면으로 전환 (투명 -> 불투명)
    public void FadeOut(float duration, System.Action onComplete = null)
    {
        // 시작 전에 fadeImage를 투명하게 설정 (씬이 보이는 상태)
        Color c = fadeImage.color;
        c.a = 0f;
        fadeImage.color = c;
        StartCoroutine(FadeRoutine(1f, duration, onComplete));
    }

    // FadeIn: 검은 화면에서 씬이 나타남 (불투명 -> 투명)
    public void FadeIn(float duration, System.Action onComplete = null)
    {
        // 시작 전에 fadeImage를 불투명하게 설정 (검은 화면)
        Color c = fadeImage.color;
        c.a = 1f;
        fadeImage.color = c;
        StartCoroutine(FadeRoutine(0f, duration, onComplete));
    }

    private IEnumerator FadeRoutine(float targetAlpha, float duration, System.Action onComplete)
    {
        Color color = fadeImage.color;
        float startAlpha = color.a;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, targetAlpha, timer / duration);
            color.a = alpha;
            fadeImage.color = color;
            yield return null;
        }

        color.a = targetAlpha;
        fadeImage.color = color;
        onComplete?.Invoke();
    }
}
