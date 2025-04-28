using UnityEngine;

public class DestroyEffect : MonoBehaviour
{
    /// <summary>
    /// 이펙트 프리팹에서 스스로 삭제하려고 만든 스크립트
    /// </summary>
    public void OnEffectEnd()
    {
        Destroy(gameObject);
    }
}
