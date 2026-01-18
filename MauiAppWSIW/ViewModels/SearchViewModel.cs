using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiAppWSIW.Models;
using MauiAppWSIW.Services;
using MauiAppWSIW.Views;
using System.Collections.ObjectModel;


namespace MauiAppWSIW.ViewModels;

public partial class SearchViewModel : BaseViewmodel
{
    private readonly MovieService _movieService;

    public ObservableCollection<Movie> Movies { get; } = new();

    public List<Genre> Genres { get; } = new()
    {
        new Genre { Name = "Alla", Id = 0 },
        new Genre { Name = "Action", Id = 28 },
        new Genre { Name = "Comedy", Id = 35 },
        new Genre { Name = "Drama", Id = 18 },
        new Genre { Name = "Horror", Id = 27 },
        new Genre { Name = "Science Fiction", Id = 878 },
    };

    [ObservableProperty]
    private Genre selectedGenre;

    [ObservableProperty]
    private string query;

    [ObservableProperty]
    private string errorMessage;

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    private int currentPage = 1;
    private bool hasMorePages = true;


    private string lastQuery = "";
    private int lastGenreId = 0;
    private bool lastWasTextSearch = true;

    public SearchViewModel(MovieService movieService)
    {
        _movieService = movieService;
        SelectedGenre = Genres.First();

        PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(ErrorMessage))
                OnPropertyChanged(nameof(HasError));
        };
    }

    [RelayCommand]
    private async Task Search()
    {
        if (IsLoading) return;

        ErrorMessage = "";
        Movies.Clear();

        var q = Query?.Trim() ?? "";
        var genreId = SelectedGenre?.Id ?? 0;

        if (string.IsNullOrWhiteSpace(q) && genreId == 0)
        {
            ErrorMessage = "Skriv en söktext eller välj en kategori.";
            return;
        }


        currentPage = 1;
        hasMorePages = true;

        lastQuery = q;
        lastGenreId = genreId;
        lastWasTextSearch = !string.IsNullOrWhiteSpace(q);

        try
        {
            IsLoading = true;

            Result<List<Movie>> result;

            if (!string.IsNullOrWhiteSpace(q))
                result = await _movieService.SearchMoviesAsync(q, currentPage);
            else
                result = await _movieService.GetMoviesByGenreAsync(genreId, currentPage);

            if (!result.IsSuccess)
            {
                ErrorMessage = result.ErrorMessage ?? "Ett fel uppstod vid sökning.";
                hasMorePages = false;
                return;
            }

            var list = result.Data ?? new List<Movie>();


            if (genreId != 0)
                list = list.Where(m => m.GenreIds?.Contains(genreId) == true).ToList();

            if (list.Count == 0)
            {
                ErrorMessage = "Inga träffar hittades.";
                hasMorePages = false;
                return;
            }

            foreach (var movie in list)
                Movies.Add(movie);
        }
        catch
        {
            ErrorMessage = "Kunde inte hämta data från API.";
            hasMorePages = false;
        }
        finally
        {
            IsLoading = false;
        }
    }


    [RelayCommand]
    private async Task LoadMore()
    {
        if (IsLoading || !hasMorePages) return;

        try
        {
            IsLoading = true;

            var nextPage = currentPage + 1;

            Result<List<Movie>> result;

            if (lastWasTextSearch)
            {
                if (string.IsNullOrWhiteSpace(lastQuery))
                {
                    hasMorePages = false;
                    return;
                }

                result = await _movieService.SearchMoviesAsync(lastQuery, nextPage);
            }
            else
            {
                if (lastGenreId == 0)
                {
                    hasMorePages = false;
                    return;
                }

                result = await _movieService.GetMoviesByGenreAsync(lastGenreId, nextPage);
            }

            if (!result.IsSuccess || result.Data == null || result.Data.Count == 0)
            {
                hasMorePages = false;
                return;
            }

            currentPage = nextPage;

            var list = result.Data;


            if (lastGenreId != 0)
                list = list.Where(m => m.GenreIds?.Contains(lastGenreId) == true).ToList();

            if (list.Count == 0)
            {
                hasMorePages = false;
                return;
            }

            foreach (var movie in list)
                Movies.Add(movie);
        }
        catch
        {
            hasMorePages = false;
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task OpenDetail(Movie movie)
    {
        if (movie is null) return;

        await Shell.Current.GoToAsync(
            nameof(MovieDetailPage),
            new Dictionary<string, object> { ["Movie"] = movie });
    }
}
