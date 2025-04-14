using UnityEngine;

public class FishManager : MonoBehaviour
{
    public static FishManager Instance { get; private set; }
    public FishDatabase fishDatabase;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            if (fishDatabase == null)
            {
                fishDatabase = Resources.Load<FishDatabase>("Data/FishDatabase");
                if (fishDatabase == null)
                    Debug.LogError("FishDatabase 에셋을 찾을 수 없습니다.");
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void CatchRandomFish()
    {
        if (fishDatabase == null || fishDatabase.fishInfos.Count == 0)
        {
            Debug.LogWarning("FishDatabase가 비어있습니다.");
            return;
        }

        FishInfo caughtFish = fishDatabase.GetRandomFish();
        if (caughtFish != null)
        {
            Debug.Log("Caught Fish: " + caughtFish.fishName +
                      " | Type: " + caughtFish.fishType +
                      " | HP: " + caughtFish.hp);
        }
        else
        {
            Debug.Log("No fish caught.");
        }
    }
}
