using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// 전역 퀘스트 처리 매니저
/// </summary>
public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }

    public event Action OnQuestUpdated;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// NPCController.AcceptQuest에서 호출: 신규 퀘스트를 플레이어 데이터에 등록
    /// </summary>
    public void AcceptQuest(PlayerQuestData pq)
    {
        var pd = PlayerDataManager.Instance.playerData;
        pd.activeQuests.Add(pq);
        PlayerDataManager.Instance.SavePlayerData();
        OnQuestUpdated?.Invoke();
    }

    /// <summary>
    /// 물고기를 잡았을 때 호출: 수행 중인 퀘스트 요구사항에 반영
    /// </summary>
    public void OnFishDefeated(FishEntity fish)
    {
        var pd = PlayerDataManager.Instance.playerData;
        bool changed = false;

        foreach (var quest in pd.activeQuests.Where(q => q.status == QuestStatus.InProgress))
        {
            foreach (var req in quest.requirements)
            {
                if (req.itemId == fish.Data.id && req.currentQuantity < req.requiredQuantity)
                {
                    req.currentQuantity = Mathf.Min(req.currentQuantity + 1, req.requiredQuantity);
                    changed = true;
                }
            }
        }

        if (changed)
        {
            PlayerDataManager.Instance.SavePlayerData();
            OnQuestUpdated?.Invoke();
        }
    }

    /// <summary>
    /// NPC 대화 시, 플레이어가 퀘스트 완료를 시도할 때 호출
    /// </summary>
    public void TryCompleteQuest(PlayerQuestData pq)
    {
        if (pq.status != QuestStatus.InProgress)
            return;

        // 모든 요구사항 충족 여부 확인
        if (pq.requirements.All(r => r.currentQuantity >= r.requiredQuantity))
        {
            // 필요 물고기 소비
            var pd = PlayerDataManager.Instance.playerData;
            foreach (var req in pq.requirements)
            {
                int needed = req.requiredQuantity;
                for (int i = pd.caughtFishes.Count - 1; i >= 0 && needed > 0; i--)
                {
                    if (pd.caughtFishes[i].fishId == req.itemId)
                    {
                        pd.caughtFishes.RemoveAt(i);
                        needed--;
                    }
                }
            }

            // 보상 지급 (예: 골드)
            //PlayerDataManager.Instance.playerData.gold += pq.reward.amount;

            // 상태 업데이트 및 이동
            pq.status = QuestStatus.Completed;
            pd.completedQuests.Add(pq);
            pd.activeQuests.Remove(pq);

            PlayerDataManager.Instance.SavePlayerData();
            OnQuestUpdated?.Invoke();
        }
    }
}
