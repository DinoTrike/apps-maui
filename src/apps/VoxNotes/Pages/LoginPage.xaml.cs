using DinoTrike.Apps.VoxNotes.ViewModels;

namespace DinoTrike.Apps.VoxNotes.Pages;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
