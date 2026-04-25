using DinoTrike.Apps.VoxNotes.ViewModels;
using Xunit;

namespace DinoTrike.Apps.VoxNotes.Tests.ViewModels;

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
