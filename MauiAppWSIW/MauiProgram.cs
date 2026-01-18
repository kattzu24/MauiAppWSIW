using MauiAppWSIW.Services;
using MauiAppWSIW.ViewModels;
using MauiAppWSIW.Views;
using Microsoft.Extensions.Logging;


namespace MauiAppWSIW
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            builder.Services.AddSingleton<AppShell>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<MoviesViewModel>();
            builder.Services.AddTransient<MovieDetailPage>();
            builder.Services.AddTransient<MovieDetailViewModel>();
            builder.Services.AddTransient<SearchViewModel>();
            builder.Services.AddTransient<SearchPage>();
            builder.Services.AddTransient<GenresViewModel>();
            builder.Services.AddTransient<GenreMovieViewModel>();
            builder.Services.AddTransient<GenreMoviePage>();
            builder.Services.AddTransient<GenrePage>();
            builder.Services.AddTransient<TopRatedMoviesViewModel>();
            builder.Services.AddTransient<TopRatedMoviesPage>();


            builder
                   .UseMauiApp<App>()
                    .ConfigureFonts(fonts =>
                    {
                        fonts.AddFont("MaterialIcons-Regular.ttf", "MaterialIcons");
                        fonts.AddFont("Inter-Regular.ttf", "InterRegular");
                        fonts.AddFont("Inter-SemiBold.ttf", "InterSemiBold");
                        fonts.AddFont("Inter-Bold.ttf", "InterBold");
                    });




            builder.Services.AddHttpClient<MovieService>(client =>
            {
                client.BaseAddress = new Uri("https://api.themoviedb.org/3/");
            });
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
