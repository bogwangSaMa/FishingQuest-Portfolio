using UnityEngine;

/// <summary>
/// UI 버튼에 연결해 FishEntity 초기화 및 동작을 간단히 테스트하는 스크립트입니다.
/// </summary>
public class FishEntityTester : MonoBehaviour
{
    [Header("테스트용 FishEntity 프리팹 & 데이터")]
    [Tooltip("FishEntity 컴포넌트가 붙어있는 프리팹")]
    public GameObject fishEntityPrefab;
    [Tooltip("테스트에 사용할 FishSO 데이터")]
    public FishSO testFishSO;
    [Tooltip("스폰 위치 (비워두면 이 오브젝트 위치 사용)")]
    public Transform spawnPoint;

    /// <summary>
    /// 버튼 클릭 시 호출: FishEntity를 Instantiate하고 초기화한 뒤 로그로 결과를 출력합니다.
    /// </summary>
    public void SpawnAndTest()
    {
        if (fishEntityPrefab == null)
        {
            Debug.LogError("[FishEntityTester] fishEntityPrefab이 설정되지 않았습니다.");
            return;
        }
        if (testFishSO == null)
        {
            Debug.LogError("[FishEntityTester] testFishSO가 설정되지 않았습니다.");
            return;
        }

        // 스폰 위치 결정
        Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position;
        GameObject go = Instantiate(fishEntityPrefab, pos, Quaternion.identity);
        var entity = go.GetComponent<FishEntity>();
        if (entity == null)
        {
            Debug.LogError("[FishEntityTester] 프리팹에 FishEntity 컴포넌트가 없습니다.");
            Destroy(go);
            return;
        }

        // 초기화 호출
        entity.Initialize(testFishSO);

        // 결과 로그 출력
        Debug.Log($"Spawned Fish: '{entity.FishName}' (ID: {entity.Id})\n" +
                  $"Size: {entity.Size:F2} (min {entity.MinSize}, max {entity.MaxSize})\n" +
                  $"HP: {entity.CurrentHp}/{entity.MaxHp}\n" +
                  $"Rarity: {entity.Rarity}\n" +
                  $"MoveSpeed: {entity.MoveSpeed}\n" +
                  $"TensionPower: {entity.TensionPower}");
    }
}
