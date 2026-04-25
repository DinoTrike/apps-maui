using DinoTrike.Apps.VoxNotes.ViewModels;

namespace DinoTrike.Apps.VoxNotes.Pages;

public partial class SettingsPage : ContentPage
{
    public SettingsPage(SettingsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
