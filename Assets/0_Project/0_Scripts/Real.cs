using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class Reel : MonoBehaviour, IPointerClickHandler
{
    // DisplayManager를 Inspector에서 할당
    public RuneManager displayManager;

    // 임의로 준비한 3개의 RuneData 에셋 (Inspector에서 할당)
    public List<RuneData> threeRunes;

    // 터치 혹은 클릭 시 호출됨
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("클릭함1");
        // 3개의 룬 데이터를 화면에 표시
        displayManager.DisplayRunes(threeRunes);
        Debug.Log("클릭함2");
    }
}
