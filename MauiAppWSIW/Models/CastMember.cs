using System.Text.Json.Serialization;

namespace MauiAppWSIW.Models
{
    public class CastMember
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("character")]
        public string Character { get; set; } = "";

        [JsonPropertyName("profile_path")]
        public string? ProfilePath { get; set; }
    }


}

