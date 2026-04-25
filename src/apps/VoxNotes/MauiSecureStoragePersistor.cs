using DinoTrike.Core.Services;

namespace DinoTrike.Apps.VoxNotes;

internal class MauiSecureStoragePersistor : ISessionPersistor
{
    public Task SaveAsync(string key, string value)
        => SecureStorage.Default.SetAsync(key, value);

    public Task<string?> LoadAsync(string key)
        => SecureStorage.Default.GetAsync(key);

    public Task RemoveAsync(string key)
    {
        SecureStorage.Default.Remove(key);
        return Task.CompletedTask;
    }
}
