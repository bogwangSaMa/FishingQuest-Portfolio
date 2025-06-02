// PetSlotUI.cs
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Button))]
public class PetSlotUI : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("UI 참조")]
    public Image iconImage;           // 펫 아이콘
    public TMP_Text levelText;        // 레벨 텍스트
    public Image[] gradeImages;       // ★ 표시용 이미지 (최대 5개)
    public Image equippedImage;       // 장착 표시용 오버레이 이미지

    [Header("드래그 설정")]
    [Tooltip("이 PetSlotUI 프리팹의 루트 오브젝트를 드래그할 때 복제용으로 할당하세요.")]
    public GameObject slotRoot;       // Prefab 루트 할당
    [Tooltip("드래그 중 슬롯을 빈칸으로 보일 스프라이트 (없으면 반투명만 적용)")]
    public Sprite placeholderSprite;

    private string _petId;
    private CanvasGroup _originalCg;   // 원본 슬롯 투명도·레이캐스트 제어용
    private Sprite _originalIcon;      // 아이콘 복원용
    private GameObject _ghost;         // 복제된 드래그용 고스트

    /// <summary>드래그 중 외부에서 참조할 수 있는 펫 ID</summary>
    public string PetId => _petId;

    void Awake()
    {
        // 원본 슬롯 CanvasGroup 준비
        _originalCg = GetComponent<CanvasGroup>();
        if (_originalCg == null)
            _originalCg = gameObject.AddComponent<CanvasGroup>();
    }

    /// <summary>
    /// 슬롯 정보 세팅
    /// </summary>
    public void Setup(string petId, Sprite icon, int level, int starCount)
    {
        _petId = petId;
        _originalIcon = icon;

        // 아이콘
        iconImage.sprite = icon;
        iconImage.preserveAspect = true;

        // 레벨
        levelText.text = $"Lv.{level}";

        // 별
        for (int i = 0; i < gradeImages.Length; i++)
            gradeImages[i].gameObject.SetActive(i < starCount);

        // 장착 표시
        bool isEquipped = PlayerDataManager.Instance
                             .playerData
                             .equippedPetIds
                             .Contains(petId);
        equippedImage.gameObject.SetActive(isEquipped);

        // 클릭 이벤트
        var btn = GetComponent<Button>();
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() =>
            PetDetailController.Instance.ShowDetail(_petId)
        );
    }

    // ──────────────────────────────────────────────
    // IBeginDragHandler, IDragHandler, IEndDragHandler
    // ──────────────────────────────────────────────

    public void OnBeginDrag(PointerEventData e)
    {
        // 1) 원본 슬롯 반투명/레이캐스트 차단, 플레이스홀더 적용
        _originalCg.alpha = 0.5f;
        _originalCg.blocksRaycasts = false;
        if (placeholderSprite != null)
            iconImage.sprite = placeholderSprite;

        // 2) 캔버스 최상위에 slotRoot 전체 복제 (worldPositionStays = true)
        var canvas = GetComponentInParent<Canvas>();
        _ghost = Instantiate(slotRoot, canvas.transform, true);
        _ghost.name = "PetGhost";
        _ghost.transform.SetAsLastSibling();

        // 3) 복제본에서 불필요한 컴포넌트 제거
        Destroy(_ghost.GetComponent<PetSlotUI>());
        var ghostBtn = _ghost.GetComponent<Button>();
        if (ghostBtn != null) Destroy(ghostBtn);

        // 4) 복제본 CanvasGroup 초기화: 완전 불투명, 레이캐스트 무시
        var oldCg = _ghost.GetComponent<CanvasGroup>();
        if (oldCg != null) DestroyImmediate(oldCg);
        var ghostCg = _ghost.AddComponent<CanvasGroup>();
        ghostCg.blocksRaycasts = false;
        ghostCg.alpha = 1f;

        // 5) 위치 동기화
        _ghost.transform.position = e.position;
    }

    public void OnDrag(PointerEventData e)
    {
        if (_ghost != null)
            _ghost.transform.position = e.position;
    }

    public void OnEndDrag(PointerEventData e)
    {
        // 1) 고스트 파괴
        if (_ghost != null)
            Destroy(_ghost);

        // 2) 원본 슬롯 복원
        _originalCg.alpha = 1f;
        _originalCg.blocksRaycasts = true;
        if (placeholderSprite != null)
            iconImage.sprite = _originalIcon;
    }

    public void CancelDrag()
    {
        // 고스트 파괴
        if (_ghost != null)
        {
            Destroy(_ghost);
            _ghost = null;
        }

        // 원본 슬롯 복원
        _originalCg.alpha = 1f;
        _originalCg.blocksRaycasts = true;
        if (placeholderSprite != null)
            iconImage.sprite = _originalIcon;
    }
}
