using System;
using System.Collections.Generic;
using Newtonsoft.Json;

[Serializable]
public class NPCDialogueData
{
    // ex: "marius_001"
    [JsonProperty("npc_id")]
    public string npc_id;

    [JsonProperty("affinity_level")]
    public int affinity_level;           // 레벨 1~10

    [JsonProperty("affinity_total")]
    public int affinity_total;           // 누적 경험치

    [JsonProperty("affinity_xp_thresholds")]
    public int[] affinity_xp_thresholds; // 경험치 기준치, 길이는 11

    // 호감도별 NPC 반응
    [JsonProperty("affinity_response")]
    public List<AffinityResponseEntry> affinity_response;

    // NPC 혼잣말 리스트
    [JsonProperty("muttering")]
    public List<string> muttering;

    // NPC 간 상호작용 기록
    [JsonProperty("npc_interactions")]
    public List<NPCInteractionEntry> npc_interactions;

    // 퀘스트별 인트로 대사 블록
    [JsonProperty("quest")]
    public List<QuestTemplate> quest;
}

[Serializable]
public class AffinityResponseEntry
{
    // -10 ~ +10
    [JsonProperty("score")]
    public int score;

    // 이제 여러 개의 반응을 갖는 리스트
    [JsonProperty("text")]
    public List<string> text;
}

[Serializable]
public class NPCInteractionEntry
{
    // 블록 고유 ID (UUID)
    [JsonProperty("id")]
    public string id;

    // 대화를 건 대상 NPC
    [JsonProperty("target_npc_id")]
    public string target_npc_id;

    [JsonProperty("target_npc_name")]
    public string target_npc_name;

    // 실제 대사 라인
    [JsonProperty("lines")]
    public List<DialogueLine> lines;
}

[Serializable]
public class DialogueLine
{
    // 말한 사람 NPC ID (예: "marius_001" 또는 "konrad_001")
    [JsonProperty("speaker")]
    public string speaker;

    // 해당 라인의 텍스트
    [JsonProperty("text")]
    public string text;
}

[Serializable]
public class QuestTemplate
{
    // ex: "quest_trout_aff1_001"
    [JsonProperty("quest_id")]
    public string quest_id;

    // 해당 블록을 생성한 호감도 레벨
    [JsonProperty("affinity_level")]
    public int affinity_level;

    [JsonProperty("requirements")]
    public List<Requirement> requirements;

    [JsonProperty("reward")]
    public Reward reward;

    // greeting / buildup / request 각각 여러 버전
    [JsonProperty("dialogues")]
    public List<QuestDialogue> dialogues;
}

[Serializable]
public class Requirement
{
    [JsonProperty("item")]
    public string item;

    [JsonProperty("quantity")]
    public QuantityRange quantity;
}

[Serializable]
public class Reward
{
    [JsonProperty("currency")]
    public string currency;

    [JsonProperty("amount")]
    public QuantityRange amount;
}

[Serializable]
public class QuantityRange
{
    [JsonProperty("min")]
    public int min;

    [JsonProperty("max")]
    public int max;
}

[Serializable]
public class QuestDialogue
{
    [JsonProperty("greeting")]
    public string greeting;

    [JsonProperty("buildup")]
    public string buildup;

    [JsonProperty("request")]
    public string request;
}
