using UnityEngine;

/// <summary>
/// 실행 직후 자동으로 LetterboxClearCamera를 가진 GameObject를 하나만 만든다.
/// 씬이 바뀌어도 파괴되지 않는다.
/// </summary>
public static class LetterboxClearCameraBootstrap
{
    // 첫 씬이 로드되기 ‘직전’에 호출
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void CreateGlobalLetterboxCamera()
    {
        // 이미 존재하면 중복 생성 방지
        if (Object.FindFirstObjectByType<LetterboxClearCamera>() != null) return;

        // GameObject + 컴포넌트 구성
        var go = new GameObject("LetterboxClearCamera");
        go.AddComponent<Camera>();
        go.AddComponent<LetterboxClearCamera>();

        Object.DontDestroyOnLoad(go); // 씬 전환 시 유지
    }
}
