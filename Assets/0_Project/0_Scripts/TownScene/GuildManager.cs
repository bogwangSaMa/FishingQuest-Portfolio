using System.Collections.Generic;
using UnityEngine;

public class GuildManager : MonoBehaviour
{
    [Header("NPC 스폰 관련")]
    [Tooltip("스폰할 NPC 프리팹 리스트 (각 NPC별로 하나씩)")]
    public List<GameObject> npcPrefabs;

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
    /// npcPrefabs에 있는 프리팹을 모두 스폰합니다.
    /// </summary>
    public void SpawnNPCs()
    {
        // (1) 이전에 스폰했던 NPC들 모두 정리
        foreach (var go in spawnedNPCs)
            if (go != null) Destroy(go);
        spawnedNPCs.Clear();

        // (2) npcPrefabs에 등록된 만큼 순회하며 스폰
        foreach (var prefab in npcPrefabs)
        {
            // X 좌표 랜덤 (필요 없으면 고정값으로 대체 가능)
            float randomX = Random.Range(spawnMinX, spawnMaxX);
            Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);

            // 프리팹 인스턴스화
            var npc = Instantiate(prefab, spawnPos, Quaternion.identity, this.transform);
            spawnedNPCs.Add(npc);
        }
    }

    /// <summary>
    /// 집에서 나갈 때 호출하여 내부 NPC들을 한꺼번에 정리합니다.
    /// </summary>
    public void ClearNPCs()
    {
        foreach (var go in spawnedNPCs)
            if (go != null) Destroy(go);
        spawnedNPCs.Clear();
    }
}
