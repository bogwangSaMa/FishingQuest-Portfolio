using UnityEngine;

public class FishingSceneManager : MonoBehaviour
{
    public void Start()
    {
        if (FadeController.Instance != null)
        {
            FadeController.Instance.FadeIn(0.5f);
        }
    }
}
