using Supabase;

namespace DinoTrike.Core.Services;

public interface ISupabaseService
{
    Client Client { get; }
    Task InitializeAsync();
}
