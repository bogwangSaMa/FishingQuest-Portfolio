using System;
using UnityEngine;

public static class FishingEventManager
{
    public static event Action OnReelPressed;
    public static event Action<GameObject> OnBaitSpawned;
    public static event Action<GameObject> OnBaitLanded;

    public static event Action OnFishingCycleStarted;  // 추가: 낚시 사이클 시작 이벤트
    public static event Action OnFishingCycleEnded;    // 낚시 사이클 종료 이벤트
    public static event Action OnReelHoldStart;
    public static event Action OnReelHoldEnd;

    public static void RaiseReelPressed()
    {
        OnReelPressed?.Invoke();
    }
    public static void RaiseReelHoldStart() 
    { 
        OnReelHoldStart?.Invoke(); 
    }
    public static void RaiseReelHoldEnd() 
    { 
        OnReelHoldEnd?.Invoke(); 
    }

    public static void RaiseBaitSpawned(GameObject bait)
    {
        OnBaitSpawned?.Invoke(bait);
    }

    public static void RaiseBaitLanded(GameObject bait)
    {
        OnBaitLanded?.Invoke(bait);
    }

    public static void RaiseFishingCycleStarted()
    {
        OnFishingCycleStarted?.Invoke();
    }

    public static void RaiseFishingCycleEnded()
    {
        OnFishingCycleEnded?.Invoke();
    }
}
