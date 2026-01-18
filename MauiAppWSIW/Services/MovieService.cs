using MauiAppWSIW.Models;
using System.Net.Http.Json;

namespace MauiAppWSIW.Services
{
    public class MovieService

    {
        private readonly HttpClient httpClient;

        public const string ApiKey = "82ba4687255c782894b0e97a3884a6f4";

        private const bool UseMockData = false;
        private Dictionary<int, string>? genreMapCache;

        private async Task<Dictionary<int, string>> GetGenreMapAsync()
        {
            if (genreMapCache != null) return genreMapCache;

            var genresResult = await GetGenresAsync();
            genreMapCache = (genresResult.IsSuccess && genresResult.Data != null)
                ? genresResult.Data.ToDictionary(g => g.Id, g => g.Name)
                : new Dictionary<int, string>();

            return genreMapCache;
        }


        public MovieService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<Result<List<Movie>>> SearchMoviesAsync(string query, int page = 1)
        {
            if (UseMockData)
                return Result<List<Movie>>.SuccessResult(GetMockMovies());

            return await ExecuteApiCallAsync(
                $"search/movie?query={Uri.EscapeDataString(query)}&page={page}&api_key={ApiKey}&language=sv-SE");
        }



        private List<Movie> GetMockMovies()
        {
            return new List<Movie>
    {
        new Movie
        {
            MovieId = 1,
            Title = "Inception",
            Description = "A mind-bending thriller",
            VoteAverage = 8.8,
            ReleaseDate = "2010-07-16",
            UrlToImage = "https://picsum.photos/300/450"
        },
        new Movie
        {
            MovieId = 2,
            Title = "The Matrix",
            Description = "Reality is an illusion",
            VoteAverage = 8.7,
            ReleaseDate = "1999-03-31",
            UrlToImage = "https://picsum.photos/300/451"
        }
    };
        }
        private async Task<Result<List<Movie>>> ExecuteApiCallAsync(string endpoint)
        {
            try
            {
                // 1) Hämta svenska först
                var responseSv = await httpClient.GetAsync(endpoint);

                if (!responseSv.IsSuccessStatusCode)
                {
                    var errorContent = await responseSv.Content.ReadAsStringAsync();
                    return Result<List<Movie>>.FailureResult(
                        $"API returned status code {responseSv.StatusCode}",
                        responseSv.StatusCode.ToString());
                }

                var svResponse = await responseSv.Content.ReadFromJsonAsync<TmdbMovieResponseDto>();

                var movies = (svResponse?.Results ?? new List<TmdbMovieDto>())
                    .Select(dto => new Movie
                    {
                        MovieId = dto.Id,
                        Title = dto.Title,
                        Description = dto.Overview,
                        VoteAverage = dto.VoteAverage,
                        ReleaseDate = dto.ReleaseDate,
                        GenreIds = dto.GenreIds ?? new List<int>(),
                        UrlToImage = string.IsNullOrWhiteSpace(dto.PosterPath)
                            ? null
                            : $"https://image.tmdb.org/t/p/w500{dto.PosterPath}"
                    })
                    .ToList();

                // 2)  hämta engelska och fyll i
                if (movies.Any(m => string.IsNullOrWhiteSpace(m.Description)))
                {
                    var endpointEn = endpoint.Replace("language=sv-SE", "language=en-US");

                    var responseEn = await httpClient.GetAsync(endpointEn);
                    if (responseEn.IsSuccessStatusCode)
                    {
                        var enResponse = await responseEn.Content.ReadFromJsonAsync<TmdbMovieResponseDto>();


                        var overviewById = (enResponse?.Results ?? new List<TmdbMovieDto>())
                            .Where(d => !string.IsNullOrWhiteSpace(d.Overview))
                            .ToDictionary(d => d.Id, d => d.Overview);

                        foreach (var movie in movies)
                        {
                            if (string.IsNullOrWhiteSpace(movie.Description) &&
                                overviewById.TryGetValue(movie.MovieId, out var enOverview))
                            {
                                movie.Description = enOverview;
                            }
                        }
                    }
                }

                var genreMap = await GetGenreMapAsync();

                foreach (var movie in movies)
                {
                    movie.Genres = movie.GenreIds
                        .Where(id => genreMap.ContainsKey(id))
                        .Select(id => genreMap[id])
                        .ToList();
                }


                return Result<List<Movie>>.SuccessResult(movies);
            }
            catch (HttpRequestException ex)
            {
                return Result<List<Movie>>.FailureResult(ex, "Network error occurred");
            }
            catch (TaskCanceledException ex)
            {
                return Result<List<Movie>>.FailureResult(ex, "The request took too long");
            }
            catch (Exception ex)
            {
                return Result<List<Movie>>.FailureResult(ex, "An unexpected error occurred");
            }
        }

        public async Task<Result<List<Movie>>> GetMoviesByGenreAsync(int genreId, int page = 1)
        {
            if (UseMockData)
                return Result<List<Movie>>.SuccessResult(GetMockMovies());

            return await ExecuteApiCallAsync(
                $"discover/movie?with_genres={genreId}&page={page}&api_key={ApiKey}&language=sv-SE");
        }


        public async Task<Result<List<Genre>>> GetGenresAsync()
        {
            try
            {
                var response = await httpClient.GetAsync(
                    $"genre/movie/list?api_key={ApiKey}&language=sv-SE");

                if (!response.IsSuccessStatusCode)
                    return Result<List<Genre>>.FailureResult("Kunde inte hämta genrer");

                var genreResponse = await response.Content.ReadFromJsonAsync<GenreResponse>();
                return Result<List<Genre>>.SuccessResult(genreResponse?.Genres ?? new List<Genre>());
            }
            catch (Exception ex)
            {
                return Result<List<Genre>>.FailureResult(ex, "Fel vid hämtning av genrer");
            }
        }
        public async Task<Result<List<Movie>>> GetPopularMoviesAsync(int page = 1)
        {
            if (UseMockData)
                return Result<List<Movie>>.SuccessResult(GetMockMovies());

            return await ExecuteApiCallAsync(
                $"movie/popular?page={page}&api_key={ApiKey}&language=sv-SE");
        }

        public async Task<Result<List<Movie>>> GetTopRatedMoviesAsync(int page = 1)
        {
            if (UseMockData)
                return Result<List<Movie>>.SuccessResult(GetMockMovies());

            return await ExecuteApiCallAsync(
                $"movie/top_rated?page={page}&api_key={ApiKey}&language=sv-SE");
        }

        public async Task<Result<List<CastMember>>> GetMovieCastAsync(int movieId)
        {
            try
            {
                var response = await httpClient.GetAsync(
                    $"movie/{movieId}/credits?api_key={ApiKey}&language=sv-SE");

                if (!response.IsSuccessStatusCode)
                    return Result<List<CastMember>>.FailureResult("Kunde inte hämta skådespelare");

                var credits = await response.Content.ReadFromJsonAsync<CastResponse>();

                var cast = credits?.Cast ?? new List<CastMember>();


                foreach (var c in cast)
                {
                    if (!string.IsNullOrWhiteSpace(c.ProfilePath))
                        c.ProfilePath = $"https://image.tmdb.org/t/p/w185{c.ProfilePath}";
                }

                return Result<List<CastMember>>.SuccessResult(cast);
            }
            catch (Exception ex)
            {
                return Result<List<CastMember>>.FailureResult(ex, "Fel vid hämtning av skådespelare");
            }
        }






    }

}
