using MauiAppWSIW.Models;
using MauiAppWSIW.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace MauiAppWSIW.ViewModels;

public class GenresViewModel : BaseViewmodel
{
    private readonly MovieService movieService;

    public ObservableCollection<Genre> Genres { get; } = new();

    public ICommand LoadGenresCommand { get; }
    public ICommand OpenGenreCommand { get; }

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

    public GenresViewModel(MovieService movieService)
    {
        this.movieService = movieService;

        LoadGenresCommand = new Command(async () => await LoadGenresAsync());
        OpenGenreCommand = new Command<Genre>(async (g) => await OpenGenreAsync(g));
    }

    public async Task LoadGenresAsync()
    {
        if (IsLoading) return;

        try
        {
            IsLoading = true;
            HasError = false;
            ErrorMessage = string.Empty;

            var result = await movieService.GetGenresAsync();

            if (result.IsSuccess && result.Data != null)
            {
                Genres.Clear();
                foreach (var g in result.Data)
                    Genres.Add(g);


                if (Genres.Count == 0)
                {
                    HasError = true;
                    ErrorMessage = "Inga genrer hittades.";
                }
            }
            else
            {
                HasError = true;
                ErrorMessage = result.ErrorMessage ?? "Kunde inte hämta genrer.";
            }
        }
        catch (Exception ex)
        {
            HasError = true;
            ErrorMessage = $"Något gick fel: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task OpenGenreAsync(Genre genre)
    {
        if (genre is null) return;


        await Shell.Current.GoToAsync(nameof(MauiAppWSIW.Views.GenreMoviePage),
            new Dictionary<string, object>
            {
                ["GenreId"] = genre.Id,
                ["GenreName"] = genre.Name
            });
    }
}
