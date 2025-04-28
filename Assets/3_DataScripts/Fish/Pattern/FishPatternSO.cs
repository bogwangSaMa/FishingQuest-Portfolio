using UnityEngine;

[CreateAssetMenu(menuName = "Fish/Pattern")]
public class FishPatternSO : ScriptableObject
{
    public string patternId;
    public string patternName;
    public float duration = 2f;

    public PatternType type;

    [Tooltip("이 패턴 상태에서 텐션 상승량 배수")]
    public float tensionMultiplier = 1f;

    [Tooltip("이 패턴 상태에서 물고기가 끌려오는 정도 (0 = 안 끌림, 1 = 그대로 끌림)")]
    public float pullResistance = 1f;

    public enum PatternType
    {
        Calm,
        Rage,
        Rampage,
        Submerge,
        Stun
    }
}
