using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiAppWSIW.Models;
using MauiAppWSIW.Services;
using MauiAppWSIW.Views;
using System.Collections.ObjectModel;

namespace MauiAppWSIW.ViewModels
{
    public partial class MoviesViewModel : BaseViewmodel
    {
        private readonly MovieService movieService;

        private int currentPage = 1;
        private bool hasMorePages = true;

        [ObservableProperty]
        private ObservableCollection<Movie> movies = new();

        [ObservableProperty]
        private string searchQuery;

        public MoviesViewModel(MovieService movieService)
        {
            this.movieService = movieService;
        }

        [RelayCommand]
        private async Task LoadPopularMovies()
        {
            if (IsLoading) return;

            try
            {
                IsLoading = true;

                currentPage = 1;
                hasMorePages = true;

                var result = await movieService.GetPopularMoviesAsync(currentPage);

                if (result.IsSuccess)
                {
                    Movies.Clear();

                    if (result.Data != null)
                    {
                        foreach (var m in result.Data)
                            Movies.Add(m);

                        if (result.Data.Count == 0)
                            hasMorePages = false;
                    }
                }
                else
                {
                    await ShowError(result.ErrorMessage ?? "Kunde inte hämta populära filmer");
                    hasMorePages = false;
                }
            }
            catch (Exception ex)
            {
                await ShowError($"Kunde inte hämta data från API: {ex.Message}");
                hasMorePages = false;
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private async Task LoadMoreMovies()
        {
            if (IsLoading || !hasMorePages) return;

            try
            {
                IsLoading = true;

                var nextPage = currentPage + 1;
                var result = await movieService.GetPopularMoviesAsync(nextPage);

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

        [RelayCommand]
        private async Task SearchMovies()
        {
            if (IsLoading) return;

            var q = SearchQuery?.Trim();
            if (string.IsNullOrWhiteSpace(q))
            {
                await ShowError("Skriv något att söka efter.");
                return;
            }

            try
            {
                IsLoading = true;

                var result = await movieService.SearchMoviesAsync(q);

                if (result.IsSuccess)
                {
                    Movies.ReplaceWith(result.Data);
                    hasMorePages = false;
                }
                else
                {
                    await ShowError(result.ErrorMessage ?? "Något gick fel vid sökning");
                }
            }
            catch (Exception ex)
            {
                await ShowError($"Kunde inte hämta data från API: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private async Task LoadMoviesByGenre(int genreId)
        {
            if (IsLoading) return;
            if (genreId == 0) return;

            try
            {
                IsLoading = true;

                var result = await movieService.GetMoviesByGenreAsync(genreId);

                if (result.IsSuccess)
                {
                    Movies.ReplaceWith(result.Data);
                    hasMorePages = false;
                }
                else
                {
                    await ShowError(result.ErrorMessage ?? "Kunde inte hämta filmer");
                }
            }
            catch (Exception ex)
            {
                await ShowError($"Kunde inte hämta data från API: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private async Task NavigateToDetails(Movie movie)
        {
            if (movie is null) return;

            await Shell.Current.GoToAsync(nameof(MovieDetailPage),
                new Dictionary<string, object>
                {
                    ["Movie"] = movie
                });
        }

        [RelayCommand]
        private async Task LoadRandomMovies()
        {
            if (IsLoading) return;

            try
            {
                IsLoading = true;

                var rnd = new Random();
                var randomPage = rnd.Next(1, 21);

                var result = await movieService.GetPopularMoviesAsync(randomPage);

                if (result.IsSuccess && result.Data != null)
                {
                    var shuffled = result.Data.OrderBy(_ => rnd.Next()).ToList();

                    Movies.Clear();
                    foreach (var m in shuffled)
                        Movies.Add(m);

                }
                else
                {
                    await ShowError(result.ErrorMessage ?? "Kunde inte hämta filmer");
                }
            }
            catch (Exception ex)
            {
                await ShowError($"Kunde inte hämta data från API: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }


        [RelayCommand]
        private async Task GoToTopRated()
        {
            await Shell.Current.GoToAsync(nameof(TopRatedMoviesPage));
        }

        [RelayCommand]
        private async Task NavigateToGenres()
        {
            await Shell.Current.GoToAsync(nameof(GenrePage));
        }

        [RelayCommand]
        private async Task GoToSearchPage()
        {
            var q = SearchQuery?.Trim() ?? string.Empty;

            await Shell.Current.GoToAsync(nameof(SearchPage),
                new Dictionary<string, object>
                {
                    ["Query"] = q
                });
        }

        private static async Task ShowError(string message)
        {
            var page = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (page != null)
                await page.DisplayAlert("Fel", message, "OK");
        }
    }

    internal static class ObservableCollectionExtensions
    {
        public static void ReplaceWith<T>(this ObservableCollection<T> collection, IEnumerable<T>? items)
        {
            collection.Clear();
            if (items == null) return;
            foreach (var item in items)
                collection.Add(item);
        }
    }

}
