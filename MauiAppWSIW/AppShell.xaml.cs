using MauiAppWSIW.Views;

namespace MauiAppWSIW
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(MovieDetailPage), typeof(MovieDetailPage));
            Routing.RegisterRoute(nameof(SearchPage), typeof(SearchPage));
            Routing.RegisterRoute(nameof(GenrePage), typeof(GenrePage));
            Routing.RegisterRoute(nameof(GenreMoviePage), typeof(GenreMoviePage));
            Routing.RegisterRoute(nameof(TopRatedMoviesPage), typeof(TopRatedMoviesPage));



        }
    }
}
