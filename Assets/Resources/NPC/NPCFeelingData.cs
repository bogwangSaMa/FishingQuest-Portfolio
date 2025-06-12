using System;
using System.Collections.Generic;
using Newtonsoft.Json;

[Serializable]
public class NPCFeelingData
{
    /// <summary>
    /// 이 대사가 속한 NPC의 ID
    /// </summary>
    [JsonProperty("npc_id")]
    public string NpcId { get; set; }

    /// <summary>
    /// 친밀도(score)별로 묶여 있는 응답 리스트
    /// JSON 키("10","9",…)는 숫자형 키로 변환 가능
    /// </summary>
    [JsonProperty("by_score")]
    public Dictionary<int, List<FeelingResponse>> ByScore { get; set; }
}

[Serializable]
public class FeelingResponse
{
    /// <summary>
    /// 원본 JSON의 response_id
    /// </summary>
    [JsonProperty("response_id")]
    public string ResponseId { get; set; }

    /// <summary>
    /// 실제 대사 텍스트
    /// </summary>
    [JsonProperty("text")]
    public string Text { get; set; }
}
