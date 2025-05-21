using UnityEngine;
using TMPro;

public class StatEntryUI : MonoBehaviour
{
    public TMP_Text statNameText;
    public TMP_Text statValueText;

    public void Setup(string name, string value)
    {
        statNameText.text = name;
        statValueText.text = value;
    }
}
