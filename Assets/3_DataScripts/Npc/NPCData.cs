/*using System;
using System.Collections.Generic;
using Newtonsoft.Json;

[Serializable]
public class NPCData
{
    [JsonProperty("npc_id")]
    public string npc_id;

    [JsonProperty("name")]
    public string name;

    [JsonProperty("role")]
    public string role;

    [JsonProperty("guild")]
    public string guild;

    [JsonProperty("affinity_level")]
    public int affinity_level;

    [JsonProperty("affinity_total")]
    public int affinity_total;

    [JsonProperty("affinity_xp_thresholds")]
    public List<int> affinity_xp_thresholds;

    [JsonProperty("personality")]
    public string personality;

    [JsonProperty("tone")]
    public string tone;

    [JsonProperty("values")]
    public List<string> values;

    [JsonProperty("preferred_response_style")]
    public string preferred_response_style;

    [JsonProperty("preferred_response_summary")]
    public PreferredResponseSummary preferred_response_summary;

    [JsonProperty("affinity_descriptions")]
    public Dictionary<string, string> affinity_descriptions;

    [JsonProperty("affinity_response")]
    public List<AffinityResponseEntry> affinityResponses;

    [JsonProperty("item_opinions")]
    public Dictionary<string, ItemOpinion> item_opinions;

    // ────────────────────────────────────────────────────────────────────
    // 새 구조: quest_templates 리스트
    // ────────────────────────────────────────────────────────────────────
    [JsonProperty("quest_templates")]
    public List<QuestTemplate> quest_templates;
}

[Serializable]
public class QuestTemplate
{
    [JsonProperty("quest_id")]
    public string quest_id;

    [JsonProperty("affinity_level")]
    public int affinity_level;

    [JsonProperty("requirements")]
    public List<Requirement> requirements;

    [JsonProperty("reward")]
    public Reward reward;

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

// (기존에 쓰이던 다른 클래스들도 그대로 유지)
[Serializable]
public class PreferredResponseSummary
{
    [JsonProperty("말투_형식")]
    public string speech_format;

    [JsonProperty("어휘_선택")]
    public string word_choice;

    [JsonProperty("태도_성향")]
    public string attitude;

    [JsonProperty("긍정적으로_평가하는_특징")]
    public List<string> positive_traits;

    [JsonProperty("부정적으로_평가하는_특징")]
    public List<string> negative_traits;
}

*//*[Serializable]
public class AffinityResponseEntry
{
    [JsonProperty("score")]
    public int score;

    [JsonProperty("text")]
    public string text;
}*//*

[Serializable]
public class ItemOpinion
{
    [JsonProperty("item_id")]
    public string item_id;

    [JsonProperty("opinion")]
    public List<string> opinion;
}
*/