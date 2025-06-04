using System.Collections.Generic;
using UnityEngine;

public class TownUIManager : MonoBehaviour
{
    [Header("UI 컨테이너")]
    public GameObject externalUIContainer;   // 외부 맵 전용 UI 패널 전체
    public GameObject internalUIContainer;   // 집 내부 전용 UI 패널 전체

    [Header("맵 Grid")]
    public GameObject gridMain;              // 외부 맵 Grid
    public HouseInteriorEntry[] houseInteriors;

    [System.Serializable]
    public struct HouseInteriorEntry
    {
        public string houseID;                 // 예: "HouseA", "HouseB" …
        public GameObject interiorGrid;        // 해당 집 내부 Grid GameObject
    }

    [Header("카메라 스크립트 (둘 다 같은 Camera GameObject에 붙여두세요)")]
    public Behaviour parallaxCamera;         // 외부 맵용 ParallaxCamera 스크립트
    public Behaviour GuildCamera;            // 집 내부용 드래그 카메라 스크립트

    private Dictionary<string, GameObject> interiorMap = new Dictionary<string, GameObject>();

    void Awake()
    {
        // 집 ID → 내부 Grid 딕셔너리로 변환
        foreach (var entry in houseInteriors)
        {
            if (!interiorMap.ContainsKey(entry.houseID))
                interiorMap.Add(entry.houseID, entry.interiorGrid);
        }

        // 초기 상태: 외부 모드
        externalUIContainer.SetActive(true);
        internalUIContainer.SetActive(false);

        gridMain.SetActive(true);
        foreach (var kvp in interiorMap)
        {
            kvp.Value.SetActive(false);
        }

        // 카메라 스크립트는 ‘하나의 카메라’ 위에 붙어 있다고 가정
        // 외부용 Parallax만 켜고, 내부용 드래그는 꺼둡니다.
        if (parallaxCamera != null) parallaxCamera.enabled = true;
        if (GuildCamera != null) GuildCamera.enabled = false;
    }

    /// <summary>
    /// 외부 맵에서 HouseIcon 혹은 HouseTilemap 터치 시 호출
    /// </summary>
    public void EnterHouse(string houseID)
    {
        // 1) UI 전환
        externalUIContainer.SetActive(false);
        internalUIContainer.SetActive(true);

        // 2) Grid 전환
        gridMain.SetActive(false);

        // 2-1) 해당 houseID에 매핑된 내부 Grid 활성화
        if (interiorMap.TryGetValue(houseID, out GameObject interiorGrid))
        {
            interiorGrid.SetActive(true);

            // 2-2) **GuildManager** 컴포넌트를 가져와서 SpawnNPCs() 호출
            var interiorManager = interiorGrid.GetComponentInChildren<GuildManager>();
            if (interiorManager != null)
            {
                interiorManager.SpawnNPCs();
            }
            else
            {
                Debug.LogWarning($"[TownUIManager] '{houseID}' interiorGrid에서 GuildManager를 찾을 수 없습니다.");
            }
        }
        else
        {
            Debug.LogError($"[TownUIManager] EnterHouse(): '{houseID}'에 매핑된 내부 Grid가 없습니다.");
        }

        // 3) 카메라 스크립트 전환
        if (parallaxCamera != null) parallaxCamera.enabled = false;
        if (GuildCamera != null) GuildCamera.enabled = true;

        // 4) 집 안으로 들어갈 때 글로벌 UI 슬라이드 아웃
        if (GlobalUIManager.Instance != null)
            GlobalUIManager.Instance.HideGlobalUI();
    }

    /// <summary>
    /// 집 내부에서 뒤로가기 버튼을 눌러 외부로 복귀할 때 호출
    /// </summary>
    public void ExitHouse(string houseID)
    {
        // 1) UI 전환
        internalUIContainer.SetActive(false);
        externalUIContainer.SetActive(true);

        // 2) Grid 전환
        gridMain.SetActive(true);

        if (interiorMap.TryGetValue(houseID, out GameObject interiorGrid))
        {
            // 2-1) 해당 Grid 비활성화
            interiorGrid.SetActive(false);

            // 2-2) 내부 NPC 정리
            var interiorManager = interiorGrid.GetComponentInChildren<GuildManager>();
            if (interiorManager != null)
            {
                interiorManager.ClearNPCs();
            }
        }

        // 3) 카메라 스크립트 전환
        if (GuildCamera != null) GuildCamera.enabled = false;
        if (parallaxCamera != null) parallaxCamera.enabled = true;

        // 4) 집 밖으로 나올 때 글로벌 UI 슬라이드 인
        if (GlobalUIManager.Instance != null)
            GlobalUIManager.Instance.ShowGlobalUI();
    }
}
