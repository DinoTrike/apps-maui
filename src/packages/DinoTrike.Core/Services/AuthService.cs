namespace DinoTrike.Core.Services;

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
        return _supabase.Client.Auth.CurrentSession;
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
