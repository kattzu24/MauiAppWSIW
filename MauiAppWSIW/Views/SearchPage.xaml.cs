using MauiAppWSIW.ViewModels;

namespace MauiAppWSIW.Views;

[QueryProperty(nameof(Query), "Query")]
public partial class SearchPage : ContentPage
{
    public string Query { get; set; }

    public SearchPage(SearchViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is SearchViewModel vm)
        {
            // Om Query skickats från MainPage ? sätt och kör sökning
            if (!string.IsNullOrWhiteSpace(Query))
            {
                vm.Query = Query;

                // Kör sökning automatiskt
                if (vm.SearchCommand?.CanExecute(null) == true)
                    vm.SearchCommand.Execute(null);

                // Om du har async-metod istället:
                // await vm.SearchAsync();
            }
        }
    }
}
