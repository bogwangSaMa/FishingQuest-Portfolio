using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class MapUIManager : MonoBehaviour
{
    public static MapUIManager Instance;

    // 더 이상 직접 DB를 관리하지 않고, 전역 DB를 참조함
    // public SpotInfoDatabase spotInfoDB;  // 제거

    public List<GameObject> mapPages; // 페이지별 지도 묶음
    public GameObject infoPanel; // Spot 정보창
    public Text nameText;
    public Text descriptionText;
    public Image spotImage; // Spot 이미지
    public Button moveButton;

    private int currentPage = 0;
    private string currentSceneName;

    void Awake()
    {
        Instance = this;

        // 전역 DB가 정상 로드되었는지 확인
        if (SceneManagerEx.Instance.spotInfoDB == null)
            Debug.LogError("[MapUIManager] 전역 SpotInfoDatabase가 null입니다.");
    }

    void Start()
    {
        UpdatePage();
        infoPanel.SetActive(false);
    }

    public void ChangePage(int delta)
    {
        currentPage += delta;
        currentPage = Mathf.Clamp(currentPage, 0, mapPages.Count - 1);
        UpdatePage();
    }

    void UpdatePage()
    {
        for (int i = 0; i < mapPages.Count; i++)
        {
            mapPages[i].SetActive(i == currentPage);
        }
    }

    public void OnSpotSelected(string spotId)
    {
        // 전역 DB를 통해 정보 가져오기
        SpotInfo info = SceneManagerEx.Instance.spotInfoDB.GetSpotInfoById(spotId);
        if (info == null) return;

        nameText.text = info.spotName;
        descriptionText.text = info.description;
        spotImage.sprite = info.spotImage;
        currentSceneName = info.sceneToLoad;

        infoPanel.SetActive(true);
        moveButton.onClick.RemoveAllListeners();
        moveButton.onClick.AddListener(() => MoveToScene(currentSceneName));
    }

    void MoveToScene(string sceneName)
    {
        Debug.Log($"[MapUIManager] Loading scene: {sceneName}");
        SceneManagerEx.Instance.LoadScene(sceneName);
    }

    public void CloseInfoPanel()
    {
        infoPanel.SetActive(false);
    }
}