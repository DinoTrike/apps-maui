using DinoTrike.Apps.VoxNotes.ViewModels;
using DinoTrike.Core.Services;
using Moq;
using Xunit;

namespace DinoTrike.Apps.VoxNotes.Tests.ViewModels;

public class LoginViewModelTests
{
    private readonly Mock<IAuthService> _authMock = new();
    private readonly LoginViewModel _sut;

    public LoginViewModelTests()
    {
        _sut = new LoginViewModel(_authMock.Object);
    }

    [Fact]
    public async Task SignIn_WithEmptyEmail_SetsStatusMessage()
    {
        _sut.Email = "";
        await _sut.SignInCommand.ExecuteAsync(null);

        Assert.Equal("Please enter your email.", _sut.StatusMessage);
        _authMock.Verify(a => a.SignInWithOtpAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task SignIn_WithValidEmail_CallsAuthService()
    {
        _sut.Email = "test@example.com";
        _authMock.Setup(a => a.SignInWithOtpAsync("test@example.com")).Returns(Task.CompletedTask);

        await _sut.SignInCommand.ExecuteAsync(null);

        _authMock.Verify(a => a.SignInWithOtpAsync("test@example.com"), Times.Once);
        Assert.Equal("Check your email for the login link.", _sut.StatusMessage);
    }

    [Fact]
    public async Task SignIn_WhenAuthFails_SetsErrorMessage()
    {
        _sut.Email = "test@example.com";
        _authMock.Setup(a => a.SignInWithOtpAsync(It.IsAny<string>()))
            .ThrowsAsync(new Exception("Network error"));

        await _sut.SignInCommand.ExecuteAsync(null);

        Assert.Contains("Network error", _sut.StatusMessage);
        Assert.False(_sut.IsBusy);
    }
}
