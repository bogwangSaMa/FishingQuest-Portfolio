using UnityEngine;

public class HitEffectManager : MonoBehaviour
{
    public static HitEffectManager Instance { get; private set; }

    [SerializeField] private GameObject hitEffectPrefab;

    private void Awake()
    {
        Instance = this;
    }

    public void PlayEffect(Vector3 worldPosition)
    {
        if (hitEffectPrefab == null) return;
        GameObject effect = Instantiate(hitEffectPrefab, worldPosition, Quaternion.identity);
    }
}