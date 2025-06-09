using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;

public class TouchSimBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod]
    static void EnableTouchSim()
    {
        EnhancedTouchSupport.Enable(); // EnhancedTouch API용
        TouchSimulation.Enable();      // 마우스를 Touch 로 변환
    }
}
