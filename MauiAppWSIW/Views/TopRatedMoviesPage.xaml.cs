using MauiAppWSIW.ViewModels;

namespace MauiAppWSIW.Views;

public partial class TopRatedMoviesPage : ContentPage
{
    private TopRatedMoviesViewModel Vm => (TopRatedMoviesViewModel)BindingContext;

    public TopRatedMoviesPage(TopRatedMoviesViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (Vm.Movies.Count == 0)
            await Vm.LoadAsync();
    }
}
