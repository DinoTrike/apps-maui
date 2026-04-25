using DinoTrike.MauiApp.ViewModels;

namespace DinoTrike.MauiApp.Pages;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
