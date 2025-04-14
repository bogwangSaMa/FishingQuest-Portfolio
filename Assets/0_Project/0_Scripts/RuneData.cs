using UnityEngine;
public enum RuneGrade
{
    Normal,
    Rare,
    Epic,
    Unique,
    Legendary,
    Mystic
}

[CreateAssetMenu(fileName = "NewRuneData", menuName = "Runes/Rune Data")]
public class RuneData : ScriptableObject
{
    // 룬의 등급 (Normal, Rare, Epic, Unique, Legendary, Mystic)
    public RuneGrade runeGrade;

    // 룬의 특성을 나타내는 숫자 (1~9)
    public int runeCharacteristic;

    // 돌(베이스) 스프라이트
    public Sprite baseSprite;

    // 문양(오버레이) 스프라이트
    public Sprite patternSprite;

    // 기타 필요한 기본 수치(예: 효과 값)
    public float baseEffectValue;
}
