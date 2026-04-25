using DinoTrike.MauiApp.ViewModels;
using Xunit;

namespace DinoTrike.MauiApp.Tests.ViewModels;

public class HomeViewModelTests
{
    [Fact]
    public void DefaultWelcomeMessage_IsSet()
    {
        var vm = new HomeViewModel();
        Assert.Equal("Welcome to DinoTrike MAUI", vm.WelcomeMessage);
    }

    [Fact]
    public async Task Refresh_UpdatesWelcomeMessage()
    {
        var vm = new HomeViewModel();
        await vm.RefreshCommand.ExecuteAsync(null);

        Assert.StartsWith("Refreshed at", vm.WelcomeMessage);
        Assert.False(vm.IsBusy);
    }
}
