using UnityEngine;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Shows aggregated stat bonuses from all equipped pets as a dynamic list of entries.
/// </summary>
public class EquippedStatsPanelUI : MonoBehaviour
{
    [Header("Stats Panel")]
    public RectTransform content;
    public GameObject statEntryPrefab;

    void OnEnable()
    {
        PlayerController.Instance.OnStatsUpdated += Refresh;
        Refresh(); // 즉시 1회 실행
    }

    void OnDisable()
    {
        if (PlayerController.Instance != null)
            PlayerController.Instance.OnStatsUpdated -= Refresh;
    }

    public void Refresh()
    {
        // 1) Clear existing entries
        foreach (Transform child in content)
            Destroy(child.gameObject);

        // 2) Get merged bonuses dictionary
        var bonuses = PetStatCalculator.CalculateAllEquippedBonuses();

        // 3) Instantiate only non-zero entries
        foreach (var kv in bonuses)
        {
            var type = kv.Key;
            var val = kv.Value;
            string name = type.ToString();
            string display = "";

            // flat bonus
            if (Mathf.Abs(val.flat) > 0.0001f)
                display += $"+{val.flat:F0} ";
            // percent bonus
            if (Mathf.Abs(val.percent) > 0.0001f)
                display += $"+{val.percent:F0}%"; 

            // Skip zero-stat entries
            if (string.IsNullOrEmpty(display))
                continue;

            // Instantiate prefab and set texts
            var go = Instantiate(statEntryPrefab, content);
            var texts = go.GetComponentsInChildren<TMP_Text>();
            if (texts.Length >= 2)
            {
                texts[0].text = name;
                texts[1].text = display.Trim();
            }
        }
    }
}
