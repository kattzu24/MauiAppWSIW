using System.Text.Json.Serialization;

namespace MauiAppWSIW.Models;

public class GenreResponse
{
    [JsonPropertyName("genres")]
    public List<Genre> Genres { get; set; } = new();
}
