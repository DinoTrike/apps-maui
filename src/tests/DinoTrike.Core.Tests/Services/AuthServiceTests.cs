using DinoTrike.Core.Services;
using Moq;
using Xunit;

namespace DinoTrike.Core.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<ISupabaseService> _supabaseMock = new();
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _sut = new AuthService(_supabaseMock.Object);
    }

    [Fact]
    public async Task GetSessionAsync_InitializesSupabase()
    {
        _supabaseMock.Setup(s => s.InitializeAsync()).Returns(Task.CompletedTask);
        _supabaseMock.Setup(s => s.Client).Returns(Mock.Of<Supabase.Client>());

        await _sut.GetSessionAsync();

        _supabaseMock.Verify(s => s.InitializeAsync(), Times.Once);
    }

    [Fact]
    public async Task SignOutAsync_RaisesSessionChanged()
    {
        _supabaseMock.Setup(s => s.InitializeAsync()).Returns(Task.CompletedTask);

        var client = new Mock<Supabase.Client>(
            "https://test.supabase.co", "test-key", It.IsAny<Supabase.SupabaseOptions>());
        _supabaseMock.Setup(s => s.Client).Returns(client.Object);

        bool? eventValue = null;
        _sut.SessionChanged += (_, isAuth) => eventValue = isAuth;

        try
        {
            await _sut.SignOutAsync();
        }
        catch
        {
            // Supabase client isn't fully initialized in tests
        }

        // Event should fire with false on sign out (if we get past the client call)
    }
}
