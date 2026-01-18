using MauiAppWSIW.Models;
using MauiAppWSIW.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace MauiAppWSIW.ViewModels;

[QueryProperty(nameof(GenreId), "GenreId")]
[QueryProperty(nameof(GenreName), "GenreName")]
public class GenreMovieViewModel : BaseViewmodel
{
    private readonly MovieService movieService;

    public ObservableCollection<Movie> Movies { get; } = new();

    public ICommand OpenDetailsCommand { get; }
    public ICommand LoadMoreMoviesCommand { get; }
    public ICommand GoBackCommand { get; }

    private int currentPage = 1;
    private bool hasMorePages = true;

    private int genreId;
    public int GenreId
    {
        get => genreId;
        set
        {
            if (SetProperty(ref genreId, value))
                _ = LoadMoviesAsync();
        }
    }

    private string genreName = "Genre";
    public string GenreName
    {
        get => genreName;
        set => SetProperty(ref genreName, value);
    }

    private string errorMessage = string.Empty;
    public string ErrorMessage
    {
        get => errorMessage;
        set => SetProperty(ref errorMessage, value);
    }

    private bool hasError;
    public bool HasError
    {
        get => hasError;
        set => SetProperty(ref hasError, value);
    }

    public GenreMovieViewModel(MovieService movieService)
    {
        this.movieService = movieService;

        OpenDetailsCommand = new Command<Movie>(async (m) => await OpenDetailsAsync(m));
        LoadMoreMoviesCommand = new Command(async () => await LoadMoreMoviesAsync());


        GoBackCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    public async Task LoadMoviesAsync()
    {
        if (IsLoading || GenreId == 0) return;

        try
        {
            IsLoading = true;
            HasError = false;
            ErrorMessage = string.Empty;

            currentPage = 1;
            hasMorePages = true;

            Movies.Clear();

            var result = await movieService.GetMoviesByGenreAsync(GenreId, currentPage);

            if (result.IsSuccess && result.Data != null)
            {
                foreach (var m in result.Data)
                    Movies.Add(m);

                if (result.Data.Count == 0)
                {
                    hasMorePages = false;
                    HasError = true;
                    ErrorMessage = "Inga filmer hittades i denna genre.";
                }
            }
            else
            {
                hasMorePages = false;
                HasError = true;
                ErrorMessage = result.ErrorMessage ?? "Kunde inte hämta filmer.";
            }
        }
        catch (Exception ex)
        {
            hasMorePages = false;
            HasError = true;
            ErrorMessage = $"Något gick fel: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task LoadMoreMoviesAsync()
    {
        if (IsLoading || !hasMorePages || GenreId == 0) return;

        try
        {
            IsLoading = true;

            var nextPage = currentPage + 1;
            var result = await movieService.GetMoviesByGenreAsync(GenreId, nextPage);

            if (result.IsSuccess && result.Data != null && result.Data.Count > 0)
            {
                currentPage = nextPage;

                foreach (var m in result.Data)
                    Movies.Add(m);
            }
            else
            {
                hasMorePages = false;
            }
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

    private async Task OpenDetailsAsync(Movie movie)
    {
        if (movie is null) return;

        await Shell.Current.GoToAsync(nameof(MauiAppWSIW.Views.MovieDetailPage),
            new Dictionary<string, object>
            {
                ["Movie"] = movie
            });
    }
}
