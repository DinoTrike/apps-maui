using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace DinoTrike.Apps.VoxNotes.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    [ObservableProperty]
    private string _welcomeMessage = "Welcome to DinoTrike MAUI";

    [ObservableProperty]
    private bool _isBusy;

    [RelayCommand]
    private async Task RefreshAsync()
    {
        try
        {
            IsBusy = true;
            await Task.Delay(500);
            WelcomeMessage = $"Refreshed at {DateTime.Now:T}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
