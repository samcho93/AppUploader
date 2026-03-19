using System.Text.Json.Serialization;

namespace PlayDeployAssistant.Models;

public class StoreListing
{
    [JsonPropertyName("short_description")]
    public string ShortDescription { get; set; } = "";

    [JsonPropertyName("full_description")]
    public string FullDescription { get; set; } = "";

    [JsonPropertyName("whats_new")]
    public string WhatsNew { get; set; } = "";

    [JsonPropertyName("category")]
    public string Category { get; set; } = "";

    [JsonPropertyName("keywords")]
    public List<string> Keywords { get; set; } = [];
}
