// StatLineUI.cs
using UnityEngine;
using TMPro;

public class StatLineUI : MonoBehaviour
{
    [SerializeField] private TMP_Text statTypeText;
    [SerializeField] private TMP_Text statValueText;

    public void Setup(StatEntry entry)
    {
        // 1) 스탯 종류
        statTypeText.text = entry.type.ToString();

        // 2) 수치: percent가 0 아니면 "%" 붙이기
        float flat = entry.value.flat;
        float percent = entry.value.percent;
        statValueText.text = percent != 0
            ? $"{percent:F0}%"
            : $"{flat}";
    }
}
