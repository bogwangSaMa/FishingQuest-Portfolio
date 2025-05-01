using System.Collections.Generic;
using UnityEngine;
using DG.Tweening; // DOTween 사용 시

public class DamageManager : MonoBehaviour
{
    public static DamageManager Instance;

    [Header("Damage Text Settings")]
    public GameObject damageTextPrefab; // DamageText 프리팹 (DamageText 컴포넌트 부착)
    public Transform damageCanvas;      // DamageCanvas (World Space Canvas)

    [Header("Pooling Settings")]
    public int initialPoolSize = 10;      // 초기 풀 크기
    private Queue<DamageText> pool = new Queue<DamageText>();

    void Awake()
    {
        // 싱글톤 패턴 적용 및 DontDestroyOnLoad 처리 (루트 오브젝트여야 함)
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializePool();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // 초기 풀을 생성하여 DamageText 오브젝트들을 비활성화 후 큐에 저장
    void InitializePool()
    {
        for (int i = 0; i < initialPoolSize; i++)
        {
            DamageText dt = Instantiate(damageTextPrefab, damageCanvas).GetComponent<DamageText>();
            dt.gameObject.SetActive(false);
            pool.Enqueue(dt);
        }
    }

    /// <summary>
    /// 데미지 텍스트를 표시하는 함수
    /// </summary>
    /// <param name="worldPosition">데미지 텍스트가 표시될 월드 좌표</param>
    /// <param name="damage">표시할 데미지 수치</param>
    /// <param name="isCrit">크리티컬 여부 (색상 등 차별화 가능)</param>
    /// <param name="riseHeight">텍스트가 위로 이동할 높이</param>
    /// <param name="duration">애니메이션 전체 지속 시간</param>
    public void ShowDamage(Vector3 worldPosition, int damage, bool isCrit = false,
                           float riseHeight = 0.2f, float duration = 0.5f)
    {
        DamageText dt;
        if (pool.Count > 0)
        {
            dt = pool.Dequeue();
        }
        else
        {
            dt = Instantiate(damageTextPrefab, damageCanvas).GetComponent<DamageText>();
        }
        dt.gameObject.SetActive(true);

        dt.ShowDamage(
            damage,
            worldPosition,
            isCrit,
            riseHeight,
            // 다섯 번째 인자를 moveDuration으로 명시,
            // fadeDuration은 기본 0.5f 사용
            moveDuration: duration,
            // onComplete만 named argument로 넘겨줌
            onComplete: () =>
            {
                dt.gameObject.SetActive(false);
                pool.Enqueue(dt);
            }
        );
    }

}
