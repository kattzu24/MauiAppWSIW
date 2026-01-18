using MauiAppWSIW.Models;
using MauiAppWSIW.ViewModels;

namespace MauiAppWSIW.Views;

public partial class MovieDetailPage : ContentPage, IQueryAttributable
{
    private readonly MovieDetailViewModel vm;

    public MovieDetailPage(MovieDetailViewModel vm)
    {
        InitializeComponent();
        this.vm = vm;
        BindingContext = vm;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Movie", out var value) && value is Movie movie)
        {
            vm.Movie = movie;
        }
    }
}
