using System.Collections.Generic;
using UnityEngine;

internal class DummyFish_Trout : IFishData
{
    public string Name => "Trout";
    public float MaxHP => 200f;
}

internal class DummyFish_Salmon : IFishData
{
    public string Name => "Salmon";
    public float MaxHP => 2000f;
}

internal class DummyFish_Shark : IFishData
{
    public string Name => "Shark";
    public float MaxHP => 10000f;
}


public static class FishData
{
    public static List<IFishData> FishList { get; } = new List<IFishData>
    {
        new DummyFish_Trout(),
        new DummyFish_Salmon(),
        new DummyFish_Shark(),

    };

    public static IFishData GetRandomFish()
    {
        int index = Random.Range(0, FishList.Count);
        return FishList[index];
    }
}
