using UnityEngine;

public class SpawnBaitReceiver : MonoBehaviour
{
    // AnimationEvent에서 호출
    public void SpawnBait()
    {
        if (BaitManager.Instance != null)
        {
            BaitManager.Instance.SpawnBait();
        }
        else
        {
            Debug.LogWarning("FishingCycleManager instance not found!");
        }
    }
}
