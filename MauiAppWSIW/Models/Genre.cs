using System.Text.Json.Serialization;

namespace MauiAppWSIW.Models
{
    public class Genre
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        public string Emoji => Id switch
        {
            28 => "🔥",   // Action
            12 => "🧭",   // Adventure
            16 => "🎨",   // Animation
            35 => "😂",   // Comedy
            80 => "🚓",   // Crime
            99 => "🎥",   // Documentary
            18 => "🎭",   // Drama
            10751 => "👨‍👩‍👧", // Family
            14 => "🧙‍♂️", // Fantasy
            36 => "📜",   // History
            27 => "👻",   // Horror
            10402 => "🎵", // Music
            9648 => "🕵️", // Mystery
            10749 => "❤️", // Romance
            878 => "🚀",   // Science Fiction
            53 => "⚡",   // Thriller
            10752 => "🎖️", // War
            37 => "🤠",   // Western
            _ => "🎬"
        };
    }
}
