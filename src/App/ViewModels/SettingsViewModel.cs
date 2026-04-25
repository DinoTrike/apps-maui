using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace DinoTrike.MauiApp.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly IAuthService _auth;

    [ObservableProperty]
    private string _appVersion = $"v{AppInfo.Current.VersionString} ({AppInfo.Current.BuildString})";

    public SettingsViewModel(IAuthService auth)
    {
        _auth = auth;
    }

    [RelayCommand]
    private async Task SignOutAsync()
    {
        await _auth.SignOutAsync();
    }
}
