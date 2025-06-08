using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapUIManager : MonoBehaviour
{
    public static MapUIManager Instance { get; private set; }

    [Header("Map Pages")]
    [SerializeField] private List<GameObject> mapPages;

    [Header("Spot Info UI")]
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private Text nameText;
    [SerializeField] private Text descriptionText;
    [SerializeField] private Image spotImage;
    [SerializeField] private Button moveButton;
    [SerializeField] private Button spotInfoBackButton;

    private int currentPage = 0;
    private string currentSceneName;

    private void Awake()
    {
        // 싱글턴 설정
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // 초기 상태
        infoPanel.SetActive(false);

        // SpotInfo 닫기 버튼
        spotInfoBackButton.onClick.AddListener(CloseInfoPanel);
    }

    private void Start()
    {
        UpdatePage();
    }

    /// <summary>
    /// 페이징용 버튼에서 호출
    /// </summary>
    public void ChangePage(int delta)
    {
        currentPage = Mathf.Clamp(currentPage + delta, 0, mapPages.Count - 1);
        UpdatePage();
    }

    private void UpdatePage()
    {
        for (int i = 0; i < mapPages.Count; i++)
            mapPages[i].SetActive(i == currentPage);
    }

    /// <summary>
    /// 지도에서 스팟을 클릭했을 때 호출
    /// </summary>
    public void OnSpotSelected(string spotId)
    {
        var info = SceneManagerEx.Instance.spotInfoDB.GetSpotInfoById(spotId);
        if (info == null) return;

        nameText.text = info.spotName;
        descriptionText.text = info.description;
        spotImage.sprite = info.spotImage;
        currentSceneName = info.sceneToLoad;

        infoPanel.SetActive(true);

        moveButton.onClick.RemoveAllListeners();
        moveButton.onClick.AddListener(() => MoveToScene(currentSceneName));
    }

    private void MoveToScene(string sceneName)
    {
        SceneManagerEx.Instance.LoadScene(sceneName);
    }

    /// <summary>
    /// SpotInfo 패널 닫기
    /// </summary>
    public void CloseInfoPanel()
    {
        infoPanel.SetActive(false);
    }
}
