using UnityEngine;
using UnityEngine.EventSystems;

public class ReelController : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    // 릴 터치 시 FishingEventManager에 이벤트를 전달하여 중앙에서 처리하도록 함
    public void OnPointerDown(PointerEventData eventData)
    {
        
        FishingEventManager.RaiseReelPressed(); // 기존 동작 유지

        if (FishingCycleManager.Instance.CurrentState == FishingCycleManager.FishingState.Fighting)
        {
            FishingEventManager.RaiseReelHoldStart(); // 추가 이벤트
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (FishingCycleManager.Instance.CurrentState == FishingCycleManager.FishingState.Fighting)
        {
            FishingEventManager.RaiseReelHoldEnd(); // 입력 종료
        }
    }

}
