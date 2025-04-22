using UnityEngine;

[System.Serializable]
public class SplashPrefabData
{
    public GameObject prefab;
    [Range(0f, 1f)] public float weight = 1f;
}

public class SplashEffectManager : MonoBehaviour
{
    public static SplashEffectManager Instance;

    [SerializeField] private SplashPrefabData[] splashPrefabs;
    [SerializeField] private Vector2 intervalRange = new Vector2(0.1f, 0.2f);

    private float timer = 0f;
    private float nextSpawnTime;
    private GameObject lastSpawnedPrefab = null;

    private void Awake()
    {
        Instance = this;
        SetNextInterval();
    }

    private void Update()
    {
        if (!FishingCycleManager.Instance || FishingCycleManager.Instance.CurrentState != FishingCycleManager.FishingState.Fighting)
            return;

        timer += Time.deltaTime;
        if (timer >= nextSpawnTime)
        {
            timer = 0f;
            SetNextInterval();
            SpawnSplash();
        }
    }

    private void SetNextInterval()
    {
        nextSpawnTime = Random.Range(intervalRange.x, intervalRange.y);
    }

    private void SpawnSplash()
    {
        Vector3 baitPos = BaitManager.Instance.GetCurrentBaitPosition();
        baitPos += Vector3.up * 1f;

        GameObject prefab = GetWeightedRandomPrefabAvoidRepeat();
        if (prefab != null)
        {
            Instantiate(prefab, baitPos, Quaternion.identity);
            lastSpawnedPrefab = prefab;
        }
    }

    private GameObject GetWeightedRandomPrefabAvoidRepeat()
    {
        // 무한루프 방지용
        const int maxAttempts = 10;

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            float totalWeight = 0f;
            foreach (var data in splashPrefabs)
                totalWeight += data.weight;

            float rand = Random.Range(0f, totalWeight);
            float current = 0f;

            foreach (var data in splashPrefabs)
            {
                current += data.weight;
                if (rand <= current)
                {
                    // 연속으로 같은 프리팹이 아니면 채택
                    if (data.prefab != lastSpawnedPrefab)
                        return data.prefab;
                    break; // 아니면 다시 뽑기
                }
            }
        }

        // 실패하면 그냥 아무거나
        return splashPrefabs[Random.Range(0, splashPrefabs.Length)].prefab;
    }
}
