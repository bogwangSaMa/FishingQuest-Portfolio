using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class FishInfo
{
    public string fishName;         // 물고기 이름
    public string description;      // 물고기 설명
    public float catchProbability;  // 물고기 잡힐 기본 확률 (또는 가중치)
    public string fishType;         // 물고기 종류
    public float hp;                  // 물고기 체력
    public Sprite fishImage;        // 물고기 이미지
}

[CreateAssetMenu(fileName = "FishDatabase", menuName = "Data/FishDatabase")]
public class FishDatabase : ScriptableObject
{
    public List<FishInfo> fishInfos; // 모든 물고기 정보 목록

    // 이름으로 물고기 정보를 검색하는 예시 함수
    public FishInfo GetFishByName(string fishName)
    {
        return fishInfos.Find(fish => fish.fishName == fishName);
    }

    // 전체 catchProbability를 고려한 랜덤 물고기 선택 예시 함수
    public FishInfo GetRandomFish()
    {
        float totalProbability = 0f;
        foreach (FishInfo fish in fishInfos)
        {
            totalProbability += fish.catchProbability;
        }

        float randomValue = Random.Range(0f, totalProbability);
        float cumulative = 0f;
        foreach (FishInfo fish in fishInfos)
        {
            cumulative += fish.catchProbability;
            if (randomValue <= cumulative)
            {
                return fish;
            }
        }
        return null;
    }
}
