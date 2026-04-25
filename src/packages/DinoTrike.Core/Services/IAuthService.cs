namespace DinoTrike.Core.Services;

public interface IAuthService
{
    event EventHandler<bool>? SessionChanged;
    Task<object?> GetSessionAsync();
    Task SignInWithOtpAsync(string email);
    Task SignOutAsync();
}
