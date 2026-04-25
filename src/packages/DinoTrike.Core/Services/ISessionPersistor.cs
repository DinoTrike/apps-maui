namespace DinoTrike.Core.Services;

public interface ISessionPersistor
{
    Task SaveAsync(string key, string value);
    Task<string?> LoadAsync(string key);
    Task RemoveAsync(string key);
}
