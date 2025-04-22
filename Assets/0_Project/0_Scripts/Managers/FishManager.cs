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

    public FishSO GetRandomFish()
    {
        if (allFish == null || allFish.Count == 0) return null;
        int index = Random.Range(0, allFish.Count);
        return allFish[index];
    }

}
