using UnityEngine;
using UnityEngine.UI;

public class FishStatusUIController : MonoBehaviour
{
    [SerializeField] private GameObject rootPanel;
    [SerializeField] private Image fishHPBar;

    public void Show()
    {
        rootPanel.SetActive(true);
    }

    public void Hide()
    {
        rootPanel.SetActive(false);
    }

    public void UpdateFishHP(float current, float max)
    {
        float ratio = Mathf.Clamp01(current / max);
        fishHPBar.fillAmount = ratio;
    }
}
