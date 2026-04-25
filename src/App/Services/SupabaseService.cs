using Supabase;

namespace DinoTrike.MauiApp.Services;

public class SupabaseService : ISupabaseService
{
    private Client? _client;

    public Client Client => _client ?? throw new InvalidOperationException("Call InitializeAsync first.");

    public async Task InitializeAsync()
    {
        if (_client is not null)
            return;

        var options = new SupabaseOptions
        {
            AutoRefreshToken = true,
            PersistSession = true,
            SessionPersistor = new MauiSessionPersistor()
        };

        _client = new Client(AppSettings.SupabaseUrl, AppSettings.SupabaseAnonKey, options);
        await _client.InitializeAsync();
    }
}

internal class MauiSessionPersistor : ISessionPersistor<Supabase.Gotrue.Session>
{
    private const string SessionKey = "supabase_session";

    public async Task SaveSession(Supabase.Gotrue.Session session)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(session);
        await SecureStorage.Default.SetAsync(SessionKey, json);
    }

    public async Task<Supabase.Gotrue.Session?> LoadSession()
    {
        var json = await SecureStorage.Default.GetAsync(SessionKey);
        if (string.IsNullOrEmpty(json))
            return null;

        return System.Text.Json.JsonSerializer.Deserialize<Supabase.Gotrue.Session>(json);
    }

    public Task DestroySession()
    {
        SecureStorage.Default.Remove(SessionKey);
        return Task.CompletedTask;
    }
}
