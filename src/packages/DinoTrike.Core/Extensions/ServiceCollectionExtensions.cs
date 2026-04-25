using DinoTrike.Core.Configuration;
using DinoTrike.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DinoTrike.Core.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDinoTrikeCore(
        this IServiceCollection services,
        IDinoTrikeConfig config)
    {
        services.AddSingleton(config);
        services.AddSingleton<ISupabaseService, SupabaseService>();
        services.AddSingleton<IAuthService, AuthService>();
        return services;
    }
}
