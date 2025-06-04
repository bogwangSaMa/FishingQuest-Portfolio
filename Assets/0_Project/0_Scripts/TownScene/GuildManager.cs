using System.Collections.Generic;
using UnityEngine;

public class GuildManager : MonoBehaviour
{
    [Header("NPC 스폰 관련")]
    [Tooltip("스폰할 NPC 프리팹 (NPC_Base.prefab)")]
    public GameObject npcPrefab;

    [Tooltip("스폰할 NPC 최소 개수")]
    public int minNPCCount = 1;

    [Tooltip("스폰할 NPC 최대 개수")]
    public int maxNPCCount = 3;

    [Header("스폰 위치 범위")]
    [Tooltip("NPC 스폰 시 고정되는 Y 좌표 (전부 동일)")]
    public float spawnY = 0f;

    [Tooltip("X 축 최소값 (왼쪽 바닥 좌표)")]
    public float spawnMinX = -3f;

    [Tooltip("X 축 최대값 (오른쪽 바닥 좌표)")]
    public float spawnMaxX = 3f;

    // 스폰된 NPC들을 나중에 관리하기 위한 리스트
    private List<GameObject> spawnedNPCs = new List<GameObject>();

    /// <summary>
    /// 집 내부 진입 시 호출합니다.
    /// 이전에 스폰된 NPC가 있으면 모두 삭제하고,
    /// 1~3개 사이로 랜덤 개수만큼 스폰합니다.
    /// </summary>
    public void SpawnNPCs()
    {
        // (1) 이전에 스폰했던 NPC들 모두 정리
        foreach (var go in spawnedNPCs)
        {
            if (go != null) Destroy(go);
        }
        spawnedNPCs.Clear();

        // (2) 스폰할 개수 결정 (최소 1, 최대 3)
        int count = Random.Range(minNPCCount, maxNPCCount + 1);

        for (int i = 0; i < count; i++)
        {
            // (3) X 좌표는 spawnMinX ~ spawnMaxX 사이에서 랜덤
            float randomX = Random.Range(spawnMinX, spawnMaxX);

            // (4) 실제 월드 좌표로 변환
            Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);

            // (5) NPC 프리팹을 스폰
            GameObject npc = Instantiate(npcPrefab, spawnPos, Quaternion.identity, this.transform);
            spawnedNPCs.Add(npc);
        }
    }

    /// <summary>
    /// 나중에 “집에서 나갈 때” 호출하여 내부 NPC들을 한꺼번에 정리할 수 있습니다.
    /// </summary>
    public void ClearNPCs()
    {
        foreach (var go in spawnedNPCs)
        {
            if (go != null) Destroy(go);
        }
        spawnedNPCs.Clear();
    }
}
