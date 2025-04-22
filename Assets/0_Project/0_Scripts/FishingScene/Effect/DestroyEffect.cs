using UnityEngine;

public class DestroyEffect : MonoBehaviour
{
    public void OnEffectEnd()
    {
        Destroy(gameObject);
    }
}
