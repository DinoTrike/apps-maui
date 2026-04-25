using DinoTrike.MauiApp.Services;

namespace DinoTrike.MauiApp;

public class AuthService : IAuthService
{
    private readonly ISupabaseService _supabase;

    public event EventHandler<bool>? SessionChanged;

    public AuthService(ISupabaseService supabase)
    {
        _supabase = supabase;
    }

    public async Task<object?> GetSessionAsync()
    {
        await _supabase.InitializeAsync();
        var session = _supabase.Client.Auth.CurrentSession;
        return session;
    }

    public async Task SignInWithOtpAsync(string email)
    {
        await _supabase.InitializeAsync();
        await _supabase.Client.Auth.SignIn(Supabase.Gotrue.Constants.SignInType.Email, email);
        SessionChanged?.Invoke(this, true);
    }

    public async Task SignOutAsync()
    {
        await _supabase.InitializeAsync();
        await _supabase.Client.Auth.SignOut();
        SessionChanged?.Invoke(this, false);
    }
}
