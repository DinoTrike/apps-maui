using DinoTrike.MauiApp.ViewModels;

namespace DinoTrike.MauiApp.Pages;

public partial class SettingsPage : ContentPage
{
    public SettingsPage(SettingsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
