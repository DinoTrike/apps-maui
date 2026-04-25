namespace DinoTrike.Core.Configuration;

public interface IDinoTrikeConfig
{
    string SupabaseUrl { get; }
    string SupabaseAnonKey { get; }
    string SentryDsn { get; }
    string Environment { get; }
    string AppVersion { get; }
}
