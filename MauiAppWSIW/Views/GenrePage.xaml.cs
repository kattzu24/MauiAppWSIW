using MauiAppWSIW.ViewModels;

namespace MauiAppWSIW.Views;

public partial class GenrePage : ContentPage
{
    private GenresViewModel Vm => (GenresViewModel)BindingContext;

    public GenrePage(GenresViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }


    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var vm = (GenresViewModel)BindingContext;
        if (vm.Genres.Count == 0)
            await vm.LoadGenresAsync();
    }
}