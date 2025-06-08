using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FishManager : MonoBehaviour
{
    public static FishManager Instance { get; private set; }

    private List<FishSO> allFish;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadAllFish();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void LoadAllFish()
    {
        allFish = Resources.LoadAll<FishSO>("Fishs").ToList();
        Debug.Log($"[FishManager] Loaded {allFish.Count} fish");
    }

    /// <summary>랜덤으로 FishSO 하나 반환</summary>
    public FishSO GetRandomFish()
    {
        if (allFish == null || allFish.Count == 0) return null;
        int index = Random.Range(0, allFish.Count);
        return allFish[index];
    }

    /// <summary>
    /// id에 해당하는 FishSO를 찾아 반환합니다.
    /// </summary>
    public FishSO GetFishSOById(string id)
    {
        if (allFish == null) return null;
        var so = allFish.FirstOrDefault(f => f.id == id);
        if (so == null)
            Debug.LogWarning($"[FishManager] FishSO not found for id: {id}");
        return so;
    }
}
