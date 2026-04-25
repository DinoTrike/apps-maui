using Supabase;

namespace DinoTrike.MauiApp.Services;

public interface ISupabaseService
{
    Client Client { get; }
    Task InitializeAsync();
}
