// PlayerPetData.cs
using System;

[Serializable]
public class PlayerPetData
{
    public string petId;     // PetSO.id 와 매핑
    public int level;        // 시작 레벨 (테스트용 기본값 1)
    public int currentExp;   // 시작 경험치 (0)
    public int starCount;    // ★ 단계 (1~5) ← 새로 추가
}
