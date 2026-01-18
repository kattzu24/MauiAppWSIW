using System.Text.Json.Serialization;

namespace MauiAppWSIW.Models
{
    public class TmdbMovieResponseDto
    {

        [JsonPropertyName("results")]
        public List<TmdbMovieDto> Results { get; set; } = new();
    }

}
