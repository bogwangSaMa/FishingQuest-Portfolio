using System.Collections.Generic;
using System;

/// <summary>
/// 플레이어가 수락한 퀘스트 인스턴스를 저장하는 데이터 구조
/// </summary>
[Serializable]
public class PlayerQuestData
{
    /// <summary>퀘스트 템플릿의 고유 ID</summary>
    public string questId;

    /// <summary>이 퀘스트를 제공한 NPC의 ID</summary>
    public string providerNpcId;

    /// <summary>수락 시점에 확정된 보상 정보</summary>
    public QuestReward reward;

    /// <summary>퀘스트 목표 아이템 및 진행량</summary>
    public List<QuestRequirement> requirements;

    /// <summary>퀘스트 현재 상태</summary>
    public QuestStatus status;

    /// <summary>퀘스트를 수락한 시각 (옵션)</summary>
    public DateTime acceptedAt;
}

/// <summary>
/// 목표 아이템 하나에 대한 정의 및 진행량 추적
/// </summary>
[Serializable]
public class QuestRequirement
{
    /// <summary>목표 아이템 ID (예: "trout")</summary>
    public string itemId;

    /// <summary>필요 개수</summary>
    public int requiredQuantity;

    /// <summary>현재까지 수집한 개수</summary>
    public int currentQuantity;
}

/// <summary>
/// 퀘스트 완료 시 지급되는 보상(화폐) 정보
/// </summary>
[Serializable]
public class QuestReward
{
    /// <summary>화폐 종류 (예: "gold")</summary>
    public string currency;

    /// <summary>보상 금액</summary>
    public int amount;
}

/// <summary>
/// 퀘스트 진행 상태
/// </summary>
public enum QuestStatus
{
    InProgress,    // 진행 중
    Completed      // 완료 (보상 수령 후)
}