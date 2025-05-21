using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// JSON에 직렬화되는 원시 스탯 데이터 컨테이너입니다.
/// </summary>
[Serializable]
public class PlayerBaseStats
{
    [Tooltip("Flat 및 Percent 스탯 엔트리 목록")]
    public List<StatEntry> stats = new List<StatEntry>();

    /// <summary>
    /// 기본 생성자: 모든 StatType에 대해 기본값(0) 엔트리를 초기화합니다.
    /// </summary>
    public PlayerBaseStats()
    {
        stats.Clear();
        foreach (StatType type in Enum.GetValues(typeof(StatType)))
        {
            stats.Add(new StatEntry
            {
                type = type,
                value = new StatValue { flat = 0f, percent = 0f }
            });
        }
    }
}
