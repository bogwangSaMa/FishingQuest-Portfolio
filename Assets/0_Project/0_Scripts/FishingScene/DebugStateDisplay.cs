using UnityEngine;

public class DebugStateDisplay : MonoBehaviour
{
    private GUIStyle labelStyle;

    void Start()
    {
        // 스타일 설정
        labelStyle = new GUIStyle
        {
            fontSize = 50,
            normal = { textColor = Color.cyan },
            fontStyle = FontStyle.Bold
        };
    }

    void OnGUI()
    {
        var manager = FishingCycleManager.Instance;
        if (manager != null)
        {
            string stateStr = $"Fishing State: {manager.CurrentState}";
            float displayedBaitingTime = 0f;

            // 상태가 WaitingBite라면 실시간 타이머 표시
            if (manager.CurrentState == FishingCycleManager.FishingState.WaitingBite)
            {
                displayedBaitingTime = Time.time - manager.BaitingStartTime;
            }
            else
            {
                displayedBaitingTime = manager.BaitingElapsedTime;
            }

            string timeStr = $"Baiting Time: {displayedBaitingTime:F2} sec";

            GUI.Label(new Rect(20, 20, 1000, 100), stateStr, labelStyle);
            GUI.Label(new Rect(20, 100, 1000, 100), timeStr, labelStyle);
        }
    }
}
