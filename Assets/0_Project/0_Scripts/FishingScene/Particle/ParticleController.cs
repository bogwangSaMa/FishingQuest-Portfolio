using UnityEngine;

public class ParticleController : MonoBehaviour
{
    private ParticleSystem ps;

    [Header("픽셀 단위 설정")]
    public float pixelsPerUnit = 16f; // 셰이더에 넘겨줄 용도

    void Awake()
    {
        ps = GetComponent<ParticleSystem>();
        ApplyPixelSnap();
    }

    /// <summary>
    /// 픽셀 퍼펙트 셰이더에 _PixelSize 전달
    /// </summary>
    void ApplyPixelSnap()
    {
        var renderer = GetComponent<ParticleSystemRenderer>();
        if (renderer != null && renderer.material != null)
        {
            float pixelSize = 1f / pixelsPerUnit;
            renderer.material.SetVector("_PixelSize", new Vector4(pixelSize, pixelSize, 0, 0));
        }
    }

    /// <summary>
    /// 외부에서 파티클을 실행할 때 호출
    /// </summary>
    public void PlayEffect(Vector3 spawnPos, float baseSpeedMax, int count, float radius)
    {
        transform.position = spawnPos;

        if (ps == null) return;

        var shape = ps.shape;
        shape.radius = radius;

        var main = ps.main;

        float baseSpeedMin = 0.2f;

        for (int i = 0; i < count; i++)
        {
            float t = Mathf.Pow(Random.value, 0.5f);
            float speed = Mathf.Lerp(baseSpeedMin, baseSpeedMax, t);

            main.startSpeed = speed;

            ps.Emit(1);
        }

        ps.Play();

        Destroy(gameObject, main.startLifetime.constantMax + 1f);
    }

}
