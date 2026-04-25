using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DinoTrike.Core.Services;

namespace DinoTrike.Apps.VoxNotes.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly IAuthService _auth;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string? _statusMessage;

    public LoginViewModel(IAuthService auth)
    {
        _auth = auth;
    }

    [RelayCommand]
    private async Task SignInAsync()
    {
        if (string.IsNullOrWhiteSpace(Email))
        {
            StatusMessage = "Please enter your email.";
            return;
        }

        try
        {
            IsBusy = true;
            StatusMessage = null;
            await _auth.SignInWithOtpAsync(Email);
            StatusMessage = "Check your email for the login link.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Sign in failed: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
