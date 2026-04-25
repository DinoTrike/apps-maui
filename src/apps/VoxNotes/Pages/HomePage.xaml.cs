using DinoTrike.Apps.VoxNotes.ViewModels;

namespace DinoTrike.Apps.VoxNotes.Pages;

public partial class HomePage : ContentPage
{
    public HomePage(HomeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
