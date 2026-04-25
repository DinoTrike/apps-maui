namespace DinoTrike.MauiApp;

public static class AppSettings
{
    public static string SupabaseUrl =>
        Environment.GetEnvironmentVariable("SUPABASE_URL") ?? "https://your-project.supabase.co";

    public static string SupabaseAnonKey =>
        Environment.GetEnvironmentVariable("SUPABASE_ANON_KEY") ?? "";

    public static string SentryDsn =>
        Environment.GetEnvironmentVariable("SENTRY_DSN") ?? "";

    public static string Environment =>
        Environment.GetEnvironmentVariable("APP_ENVIRONMENT") ?? "development";
}
