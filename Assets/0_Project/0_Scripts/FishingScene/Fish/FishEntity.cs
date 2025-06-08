using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class FishEntity : MonoBehaviour
{
    public FishSO Data { get; private set; }
    public int CurrentHp { get; private set; }
    public float Size { get; private set; }

    // ★ 결과 저장 프로퍼티
    public List<(ItemSO item, int count)> Drops { get; private set; }
    public List<StatEntry> BonusStats { get; private set; }

    private SpriteRenderer spriteRenderer;

    public void Initialize(FishSO fishData)
    {
        Data = fishData;
        CurrentHp = Data.maxHp;
        Size = Data.GetRandomSize();
        transform.localScale = Vector3.one * Size;

        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = Data.sprite;

        // 보너스 스탯 미리 뽑아두고
        BonusStats = Data.GetRandomBonusStats();
    }

    public void TakeDamage(int amount)
    {
        CurrentHp = Mathf.Max(CurrentHp - amount, 0);
        if (CurrentHp <= 0) OnDefeated();
    }

    private void OnDefeated()
    {
        // 1) 드랍 결정 → 프로퍼티에 저장
        Drops = new List<(ItemSO, int)>();
        foreach (var reward in Data.rewards)
        {
            if (Random.value <= reward.dropRate)
            {
                int cnt = Random.Range(reward.minAmount, reward.maxAmount + 1);
                Drops.Add((reward.item, cnt));
            }
        }

        // 2) 매니저에 FishEntity만 넘기기
        FishingCycleManager.Instance.OnFishDefeated(this);

        // 3) 오브젝트 제거
        Destroy(gameObject);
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

}
