using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// List[int] 형태의 가중치에서 무작위 인덱스를 뽑아주는 유틸리티
/// </summary>
public static class WeightedRandomPicker
{
    public static int SelectIndex(List<int> weights)
    {
        int total = 0;
        foreach (int w in weights) total += w;

        int r = Random.Range(0, total);
        int sum = 0;
        for (int i = 0; i < weights.Count; i++)
        {
            sum += weights[i];
            if (r < sum) return i;
        }
        return weights.Count - 1;
    }
}
