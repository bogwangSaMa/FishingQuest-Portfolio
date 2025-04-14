using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class RuneManager : MonoBehaviour
{
    // 룬 UI 프리팹: 반드시 Image 컴포넌트를 포함한 GameObject여야 합니다.
    public GameObject runeUIPrefab;

    // 룬 UI를 배치할 부모 컨테이너 (예: Panel)
    public Transform runeUIContainer;

    // Panel 배경의 Image 컴포넌트 (Panel GameObject에 부착된 Image)
    public Image panelImage;

    // 어두운 배경 색상 (예: 반투명 검정)
    public Color darkenedColor = new Color(0f, 0f, 0f, 0.5f);
    // 기본 배경 색상 (필요시 원래 색으로 복구)
    public Color normalColor = Color.white;

    /// <summary>
    /// 전달받은 룬 데이터를 기반으로 UI에 룬을 표시하고, 배경을 어둡게 만듭니다.
    /// </summary>
    /// <param name="runesToDisplay">표시할 RuneData 리스트</param>
    public void DisplayRunes(List<RuneData> runesToDisplay)
    {
        if (panelImage != null)
        {
            panelImage.color = darkenedColor;
        }
        else
        {
            Debug.LogWarning("panelImage가 할당되지 않았습니다.");
        }

        foreach (Transform child in runeUIContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (RuneData rune in runesToDisplay)
        {
            GameObject runeUI = Instantiate(runeUIPrefab, runeUIContainer);

            // 프리팹 구조: BaseImage와 PatternImage 두 자식을 가진다고 가정합니다.
            Transform baseImageTransform = runeUI.transform.Find("Base");
            Transform patternImageTransform = runeUI.transform.Find("Pattern");

            if (baseImageTransform != null)
            {
                Image baseImage = baseImageTransform.GetComponent<Image>();
                if (baseImage != null)
                {
                    baseImage.sprite = rune.baseSprite;
                }
            }
            else
            {
                Debug.LogWarning("BaseImage 자식이 프리팹에 없습니다.");
            }

            if (patternImageTransform != null)
            {
                Image patternImage = patternImageTransform.GetComponent<Image>();
                if (patternImage != null)
                {
                    patternImage.sprite = rune.patternSprite;
                }
            }
            else
            {
                Debug.LogWarning("PatternImage 자식이 프리팹에 없습니다.");
            }
        }
    }
}
