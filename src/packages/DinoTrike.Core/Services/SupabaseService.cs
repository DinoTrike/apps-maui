using DinoTrike.Core.Configuration;
using Supabase;

namespace DinoTrike.Core.Services;

public class SupabaseService : ISupabaseService
{
    private readonly IDinoTrikeConfig _config;
    private readonly ISessionPersistor _persistor;
    private Client? _client;

    public SupabaseService(IDinoTrikeConfig config, ISessionPersistor persistor)
    {
        _config = config;
        _persistor = persistor;
    }

    public Client Client => _client ?? throw new InvalidOperationException("Call InitializeAsync first.");

    public async Task InitializeAsync()
    {
        if (_client is not null)
            return;

        var options = new SupabaseOptions
        {
            AutoRefreshToken = true,
            PersistSession = true,
            SessionPersistor = new SessionPersistorAdapter(_persistor)
        };

        _client = new Client(_config.SupabaseUrl, _config.SupabaseAnonKey, options);
        await _client.InitializeAsync();
    }
}

internal class SessionPersistorAdapter : ISessionPersistor<Supabase.Gotrue.Session>
{
    private const string SessionKey = "supabase_session";
    private readonly ISessionPersistor _inner;

    public SessionPersistorAdapter(ISessionPersistor inner) => _inner = inner;

    public async Task SaveSession(Supabase.Gotrue.Session session)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(session);
        await _inner.SaveAsync(SessionKey, json);
    }

    public async Task<Supabase.Gotrue.Session?> LoadSession()
    {
        var json = await _inner.LoadAsync(SessionKey);
        if (string.IsNullOrEmpty(json))
            return null;
        return System.Text.Json.JsonSerializer.Deserialize<Supabase.Gotrue.Session>(json);
    }

    public Task DestroySession()
        => _inner.RemoveAsync(SessionKey);
}
