using MauiAppWSIW.Models;
using MauiAppWSIW.ViewModels;

namespace MauiAppWSIW
{
    public partial class MainPage : ContentPage
    {
        private readonly MoviesViewModel moviesViewModel;

        public MainPage(MoviesViewModel moviesViewModel)
        {
            InitializeComponent();
            this.moviesViewModel = moviesViewModel;
            BindingContext = moviesViewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            var vm = (MoviesViewModel)BindingContext;
            if (vm.Movies.Count == 0)
                await vm.LoadPopularMoviesCommand.ExecuteAsync(null);
        }


    }

}
