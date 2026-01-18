using MauiAppWSIW.ViewModels;

namespace MauiAppWSIW.Views;

public partial class GenreMoviePage : ContentPage
{
	public GenreMoviePage(GenreMovieViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }
}