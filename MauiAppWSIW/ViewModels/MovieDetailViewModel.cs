using MauiAppWSIW.Models;
using MauiAppWSIW.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace MauiAppWSIW.ViewModels;

public class MovieDetailViewModel : BaseViewmodel
{
    private readonly MovieService movieService;

    public MovieDetailViewModel(MovieService movieService)
    {
        this.movieService = movieService;
        Cast = new ObservableCollection<CastMember>();

        GoBackCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    public ICommand GoBackCommand { get; }

    private Movie _movie;
    public Movie Movie
    {
        get => _movie;
        set
        {
            _movie = value;
            OnPropertyChanged(nameof(Movie));
            _ = LoadCastAsync();
        }
    }

    public ObservableCollection<CastMember> Cast { get; }

    private bool _isCastLoading;
    public bool IsCastLoading
    {
        get => _isCastLoading;
        set
        {
            _isCastLoading = value;
            OnPropertyChanged(nameof(IsCastLoading));
        }
    }

    public async Task LoadCastAsync()
    {
        if (Movie == null || Movie.MovieId == 0) return;
        if (IsCastLoading) return;

        try
        {
            IsCastLoading = true;

            var result = await movieService.GetMovieCastAsync(Movie.MovieId);

            Cast.Clear();
            if (result.IsSuccess && result.Data != null)
            {
                foreach (var c in result.Data.Take(12))
                    Cast.Add(c);
            }
        }
        finally
        {
            IsCastLoading = false;
        }
    }
}
