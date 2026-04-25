using DinoTrike.Core.Services;

namespace DinoTrike.Apps.VoxNotes;

public partial class AppShell : Shell
{
    private readonly IAuthService _auth;

    public AppShell(IAuthService auth)
    {
        InitializeComponent();
        _auth = auth;

        Routing.RegisterRoute("login", typeof(Pages.LoginPage));

        _auth.SessionChanged += OnSessionChanged;
        NavigateToInitialRoute();
    }

    private async void NavigateToInitialRoute()
    {
        var session = await _auth.GetSessionAsync();
        if (session is null)
            await GoToAsync("//login");
        else
            await GoToAsync("//main/home");
    }

    private async void OnSessionChanged(object? sender, bool isAuthenticated)
    {
        if (isAuthenticated)
            await GoToAsync("//main/home");
        else
            await GoToAsync("//login");
    }
}
