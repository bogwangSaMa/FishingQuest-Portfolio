using System.Collections.Generic;
using UnityEngine;

public class SkillEffectPool : MonoBehaviour
{
    public static SkillEffectPool I { get; private set; }

    [SerializeField] private GameObject genericEffectPrefab;
    private Queue<SkillEffect> pool = new Queue<SkillEffect>();

    private void Awake()
    {
        if (I == null) I = this;
        else Destroy(gameObject);

        for (int i = 0; i < 5; i++)  // 초기 5개 만들어두기
        {
            var effect = Instantiate(genericEffectPrefab, transform).GetComponent<SkillEffect>();
            effect.gameObject.SetActive(false);
            pool.Enqueue(effect);
        }
    }

    public SkillEffect Get()
    {
        if (pool.Count > 0)
        {
            var effect = pool.Dequeue();
            effect.gameObject.SetActive(true);
            return effect;
        }
        else
        {
            var effect = Instantiate(genericEffectPrefab, transform).GetComponent<SkillEffect>();
            return effect;
        }
    }

    public void Release(SkillEffect effect)
    {
        effect.gameObject.SetActive(false);
        pool.Enqueue(effect);
    }
}
