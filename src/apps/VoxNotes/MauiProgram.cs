using CommunityToolkit.Maui;
using DinoTrike.Apps.VoxNotes.Pages;
using DinoTrike.Apps.VoxNotes.ViewModels;
using DinoTrike.Core.Extensions;
using DinoTrike.Core.Services;
using Microsoft.Extensions.Logging;

namespace DinoTrike.Apps.VoxNotes;

public static class MauiProgram
{
    public static Microsoft.Maui.Hosting.MauiApp CreateMauiApp()
    {
        var builder = Microsoft.Maui.Hosting.MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.UseSentry(options =>
        {
            options.Dsn = AppSettings.Instance.SentryDsn;
            options.TracesSampleRate = 0.1;
            options.AutoSessionTracking = true;
            options.Environment = AppSettings.Instance.Environment;
        });

#if DEBUG
        builder.Logging.AddDebug();
        builder.AddMauiDevFlowAgent();
#endif

        builder.Services.AddSingleton<ISessionPersistor, MauiSecureStoragePersistor>();
        builder.Services.AddDinoTrikeCore(AppSettings.Instance);

        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<SettingsViewModel>();
        builder.Services.AddTransient<SettingsPage>();

        return builder.Build();
    }
}
