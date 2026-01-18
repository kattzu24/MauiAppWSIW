namespace MauiAppWSIW.Models
{
    public class Movie
    {
        public int MovieId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public double VoteAverage { get; set; }
        public string ReleaseDate { get; set; }
        public List<int> GenreIds { get; set; } = new List<int>();
        public List<string> Genres { get; set; } = new List<string>();


        public string? Url { get; set; }
        public string? UrlToImage { get; set; }

        public string GenresString => string.Join(" • ", Genres);
    }


}

