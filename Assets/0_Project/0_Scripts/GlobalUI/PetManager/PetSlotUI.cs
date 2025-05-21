using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Button))]
public class PetSlotUI : MonoBehaviour
{
    [Header("UI 참조")]
    public Image iconImage;
    public TMP_Text levelText;
    public Image[] gradeImages;  // ★ 표시용 이미지 5개

    private string petId;

    /// <summary>
    /// 슬롯에 데이터를 세팅하고, 클릭 시 상세창을 연다.
    /// </summary>
    public void Setup(string petId, Sprite icon, int level, int starCount)
    {
        this.petId = petId;
        Debug.Log(petId);

        // 아이콘
        iconImage.sprite = icon;

        // 레벨
        levelText.text = $"Lv.{level}";

        // ★ 개수만큼 활성화
        for (int i = 0; i < gradeImages.Length; i++)
            gradeImages[i].gameObject.SetActive(i < starCount);

        // 클릭 리스너 (중복 방지 위해 한 번만)
        var btn = GetComponent<Button>();
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() =>
        {
            PetDetailController.Instance.ShowDetail(petId);
        });
    }
}
