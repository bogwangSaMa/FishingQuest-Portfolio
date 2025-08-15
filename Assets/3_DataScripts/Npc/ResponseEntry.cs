using System;
using Newtonsoft.Json;

[Serializable]
public class ResponseEntry
{
    [JsonProperty("id")]
    public string id;

    [JsonProperty("refined")]
    public string refined;

    [JsonProperty("score")]
    public int score;
}
