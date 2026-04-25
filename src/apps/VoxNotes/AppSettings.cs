using DinoTrike.Core.Configuration;

namespace DinoTrike.Apps.VoxNotes;

public class AppSettings : IDinoTrikeConfig
{
    public static readonly AppSettings Instance = new();

    public string SupabaseUrl =>
        System.Environment.GetEnvironmentVariable("SUPABASE_URL") ?? "https://your-project.supabase.co";

    public string SupabaseAnonKey =>
        System.Environment.GetEnvironmentVariable("SUPABASE_ANON_KEY") ?? "";

    public string SentryDsn =>
        System.Environment.GetEnvironmentVariable("SENTRY_DSN") ?? "";

    public string Environment =>
        System.Environment.GetEnvironmentVariable("APP_ENVIRONMENT") ?? "development";

    public string AppVersion => $"v{AppInfo.Current.VersionString} ({AppInfo.Current.BuildString})";
}
