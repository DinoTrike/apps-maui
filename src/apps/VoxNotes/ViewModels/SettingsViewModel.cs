using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DinoTrike.Core.Configuration;
using DinoTrike.Core.Services;

namespace DinoTrike.Apps.VoxNotes.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly IAuthService _auth;

    [ObservableProperty]
    private string _appVersion;

    public SettingsViewModel(IAuthService auth, IDinoTrikeConfig config)
    {
        _auth = auth;
        _appVersion = config.AppVersion;
    }

    [RelayCommand]
    private async Task SignOutAsync()
    {
        await _auth.SignOutAsync();
    }
}
