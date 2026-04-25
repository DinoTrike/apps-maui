using DinoTrike.MauiApp.ViewModels;

namespace DinoTrike.MauiApp.Pages;

public partial class HomePage : ContentPage
{
    public HomePage(HomeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
