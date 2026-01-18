using MauiAppWSIW.Models;
using MauiAppWSIW.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace MauiAppWSIW.ViewModels;

public class TopRatedMoviesViewModel : BaseViewmodel
{
    private readonly MovieService movieService;

    public ObservableCollection<Movie> Movies { get; } = new();

    public ICommand LoadCommand { get; }
    public ICommand LoadMoreCommand { get; }
    public ICommand OpenDetailsCommand { get; }

    private int currentPage = 1;
    private bool hasMorePages = true;

    private bool hasError;
    public bool HasError
    {
        get => hasError;
        set => SetProperty(ref hasError, value);
    }

    private string errorMessage = string.Empty;
    public string ErrorMessage
    {
        get => errorMessage;
        set => SetProperty(ref errorMessage, value);
    }

    public TopRatedMoviesViewModel(MovieService movieService)
    {
        this.movieService = movieService;

        LoadCommand = new Command(async () => await LoadAsync());
        LoadMoreCommand = new Command(async () => await LoadMoreAsync());
        OpenDetailsCommand = new Command<Movie>(async (m) => await OpenDetailsAsync(m));
    }


    public async Task LoadAsync()
    {
        if (IsLoading) return;

        try
        {
            IsLoading = true;
            HasError = false;
            ErrorMessage = string.Empty;

            currentPage = 1;
            hasMorePages = true;

            var result = await movieService.GetTopRatedMoviesAsync(currentPage);

            if (result.IsSuccess && result.Data != null)
            {
                Movies.Clear();
                foreach (var m in result.Data)
                    Movies.Add(m);

                if (result.Data.Count == 0)
                    hasMorePages = false;
            }
            else
            {
                hasMorePages = false;
                HasError = true;
                ErrorMessage = result.ErrorMessage ?? "Kunde inte hämta topprankade filmer.";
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


    private async Task LoadMoreAsync()
    {
        if (IsLoading || !hasMorePages) return;

        try
        {
            IsLoading = true;

            var nextPage = currentPage + 1;
            var result = await movieService.GetTopRatedMoviesAsync(nextPage);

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
            new Dictionary<string, object> { ["Movie"] = movie });
    }
}
