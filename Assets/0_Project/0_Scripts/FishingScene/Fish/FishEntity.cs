using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(SpriteRenderer))]
public class FishEntity : MonoBehaviour
{
    /// <summary>
    /// 원본 스태틱 데이터 참조 (SO)
    /// </summary>
    public FishSO Data { get; private set; }

    /// <summary>
    /// 런타임 현재 체력
    /// </summary>
    public int CurrentHp { get; private set; }

    /// <summary>
    /// 스폰 시 결정된 크기 (GetRandomSize에 기반)
    /// </summary>
    public float Size { get; private set; }

    private SpriteRenderer spriteRenderer;

    /// <summary>
    /// FishSO를 기반으로 엔티티 초기화
    /// </summary>
    public void Initialize(FishSO fishData)
    {
        Data = fishData;

        // 체력 및 크기 세팅
        CurrentHp = Data.maxHp;
        Size = Data.GetRandomSize();
        transform.localScale = Vector3.one * Size;

        // 스프라이트 설정
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = Data.sprite;
    }

    // SO의 모든 주요 필드를 외부에서 접근하기 위한 속성들
    public string Id => Data.id;
    public string FishName => Data.fishName;
    public Sprite Sprite => Data.sprite;
    public string Description => Data.description;

    public float MinSize => Data.minSize;
    public float MaxSize => Data.maxSize;
    public float MoveSpeed => Data.moveSpeed;

    public FishSO.Rarity Rarity => Data.rarity;
    public int MaxHp => Data.maxHp;
    public float TensionPower => Data.tensionPower;

    public List<string> PreferredBaits => Data.preferredBaits;
    public List<RewardItem> Rewards => Data.rewards;
    public List<PatternWeight> PatternPool => Data.patternPool;

    /// <summary>
    /// 데미지를 입힐 때 호출
    /// </summary>
    public void TakeDamage(int amount)
    {
        CurrentHp = Mathf.Max(CurrentHp - amount, 0);
        // TODO: HP UI 갱신

        if (CurrentHp <= 0)
            OnDefeated();
    }

    /// <summary>
    /// 체력이 0이 되어 제압되었을 때 처리
    /// </summary>
    private void OnDefeated()
    {
        // 드랍 아이템 처리
        foreach (var reward in Rewards)
        {
            if (Random.value <= reward.dropRate)
            {
                int count = Random.Range(reward.minAmount, reward.maxAmount + 1);
                // RewardManager.Instance.Spawn(reward.itemId, count, transform.position);
            }
        }

        // 물고기 제거
        Destroy(gameObject);

        // 매니저 콜백
        //FishingCycleManager.Instance.OnFishDefeated(this);
    }

    // 향후 패턴 실행, 행동 제어를 위한 메서드 추가 가능
}
