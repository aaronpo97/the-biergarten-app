using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AwesomeAssertions;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Tests.Users.TestSupport;
using Biergarten.Api.Features.Users.Identity;
using Biergarten.Api.Features.Users.Repository;
using Biergarten.Api.Features.Users.Services;
using Biergarten.Configuration;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Moq;

namespace Biergarten.Api.Features.Tests.Users.Services;

public class TokenServiceRefreshTests
{
    private readonly Mock<IRefreshTokenHasher> _refreshTokenHasherMock;
    private readonly Mock<IRefreshTokenRepository> _refreshTokenRepositoryMock;
    private readonly Mock<ITokenInfrastructure> _tokenInfraMock;
    private readonly TokenService _tokenService;
    private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;

    public TokenServiceRefreshTests()
    {
        _tokenInfraMock = new Mock<ITokenInfrastructure>();
        _refreshTokenHasherMock = new Mock<IRefreshTokenHasher>();
        _refreshTokenRepositoryMock = new Mock<IRefreshTokenRepository>();
        _userManagerMock = UserManagerMockFactory.Create();

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    [ConfigurationKeys.AccessTokenSecret] =
                        "test-access-secret-that-is-very-long-1234567890",
                    [ConfigurationKeys.RefreshTokenSecret] =
                        "test-refresh-secret-that-is-very-long-1234567890",
                    [ConfigurationKeys.ConfirmationTokenSecret] =
                        "test-confirmation-secret-that-is-very-long-1234567890",
                }
            )
            .Build();

        _tokenService = new TokenService(
            _tokenInfraMock.Object,
            _refreshTokenHasherMock.Object,
            _refreshTokenRepositoryMock.Object,
            _userManagerMock.Object,
            configuration
        );
    }

    [Fact]
    public async Task RefreshTokenAsync_WithValidRefreshToken_ReturnsNewTokens()
    {
        // Arrange
        Guid userId = Guid.NewGuid();
        const string username = "testuser";
        const string refreshToken = "valid-refresh-token";

        List<Claim> claims = new()
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        ClaimsIdentity claimsIdentity = new(claims);
        ClaimsPrincipal principal = new(claimsIdentity);

        ApplicationUser user = new() { Id = userId, UserName = username };

        _tokenInfraMock
            .Setup(x => x.ValidateJwtAsync(refreshToken, It.IsAny<string>()))
            .ReturnsAsync(principal);

        _tokenInfraMock
            .Setup(x => x.GenerateJwt(userId, username, It.IsAny<DateTime>(), It.IsAny<string>()))
            .Returns(
                (Guid _, string _, DateTime _, string _) => $"generated-token-{Guid.NewGuid()}"
            );

        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(refreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                new RefreshToken { UserAccountId = userId, Expiry = DateTime.UtcNow.AddDays(1) }
            );

        _userManagerMock.Setup(x => x.FindByIdAsync(userId.ToString())).ReturnsAsync(user);

        // Act
        RefreshTokenResult result = await _tokenService.RefreshTokenAsync(refreshToken);

        // Assert
        result.Should().NotBeNull();
        result.UserId.Should().Be(userId);
        result.Username.Should().Be(username);
        result.AccessToken.Should().NotBeEmpty();
        result.RefreshToken.Should().NotBeEmpty();

        _userManagerMock.Verify(x => x.FindByIdAsync(userId.ToString()), Times.Once);

        // Verify tokens were generated (called twice - once for access, once for refresh)
        _tokenInfraMock.Verify(
            x =>
                x.GenerateJwt(
                    It.IsAny<Guid>(),
                    It.IsAny<string>(),
                    It.IsAny<DateTime>(),
                    It.IsAny<string>()
                ),
            Times.Exactly(2)
        );
    }

    [Fact]
    public async Task RefreshTokenAsync_WithValidRefreshToken_RotatesTokenInOneRepositoryCall()
    {
        // Arrange
        Guid userId = Guid.NewGuid();
        const string username = "testuser";
        const string refreshToken = "valid-refresh-token";

        List<Claim> claims = new()
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        ClaimsIdentity claimsIdentity = new(claims);
        ClaimsPrincipal principal = new(claimsIdentity);

        ApplicationUser user = new() { Id = userId, UserName = username };
        RefreshToken storedToken = new()
        {
            UserRefreshTokenId = Guid.NewGuid(),
            UserAccountId = userId,
            Expiry = DateTime.UtcNow.AddDays(1),
        };

        _tokenInfraMock
            .Setup(x => x.ValidateJwtAsync(refreshToken, It.IsAny<string>()))
            .ReturnsAsync(principal);

        _tokenInfraMock
            .Setup(x => x.GenerateJwt(userId, username, It.IsAny<DateTime>(), It.IsAny<string>()))
            .Returns(
                (Guid _, string _, DateTime _, string _) => $"generated-token-{Guid.NewGuid()}"
            );

        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(refreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(storedToken);

        _userManagerMock.Setup(x => x.FindByIdAsync(userId.ToString())).ReturnsAsync(user);

        // Act
        await _tokenService.RefreshTokenAsync(refreshToken);

        // Assert: the old token is revoked and its replacement inserted in one atomic call,
        // rather than two separate repository round trips that could partially fail.
        _refreshTokenRepositoryMock.Verify(
            x =>
                x.RotateAsync(
                    storedToken,
                    It.Is<RefreshToken>(t => t.UserAccountId == userId),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
        _refreshTokenRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
    }

    [Fact]
    public async Task RefreshTokenAsync_WhenRotationFails_ThrowsUnauthorizedException()
    {
        // Arrange
        Guid userId = Guid.NewGuid();
        const string username = "testuser";
        const string refreshToken = "valid-refresh-token";

        List<Claim> claims = new()
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        ClaimsIdentity claimsIdentity = new(claims);
        ClaimsPrincipal principal = new(claimsIdentity);

        ApplicationUser user = new() { Id = userId, UserName = username };

        _tokenInfraMock
            .Setup(x => x.ValidateJwtAsync(refreshToken, It.IsAny<string>()))
            .ReturnsAsync(principal);

        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(refreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                new RefreshToken { UserAccountId = userId, Expiry = DateTime.UtcNow.AddDays(1) }
            );

        _userManagerMock.Setup(x => x.FindByIdAsync(userId.ToString())).ReturnsAsync(user);

        // Simulates another concurrent request having already consumed this token.
        _refreshTokenRepositoryMock
            .Setup(x =>
                x.RotateAsync(
                    It.IsAny<RefreshToken>(),
                    It.IsAny<RefreshToken>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ThrowsAsync(
                new UnauthorizedException(
                    "Refresh token is invalid, expired, or has already been used"
                )
            );

        // Act & Assert
        await FluentActions
            .Invoking(async () => await _tokenService.RefreshTokenAsync(refreshToken))
            .Should()
            .ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task RefreshTokenAsync_WithInvalidRefreshToken_ThrowsUnauthorizedException()
    {
        // Arrange
        const string invalidToken = "invalid-refresh-token";

        _tokenInfraMock
            .Setup(x => x.ValidateJwtAsync(invalidToken, It.IsAny<string>()))
            .ThrowsAsync(new UnauthorizedException("Invalid refresh token"));

        // Act & Assert
        await FluentActions
            .Invoking(async () => await _tokenService.RefreshTokenAsync(invalidToken))
            .Should()
            .ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task RefreshTokenAsync_WithExpiredRefreshToken_ThrowsUnauthorizedException()
    {
        // Arrange
        const string expiredToken = "expired-refresh-token";

        _tokenInfraMock
            .Setup(x => x.ValidateJwtAsync(expiredToken, It.IsAny<string>()))
            .ThrowsAsync(new UnauthorizedException("Refresh token has expired"));

        // Act & Assert
        await FluentActions
            .Invoking(async () => await _tokenService.RefreshTokenAsync(expiredToken))
            .Should()
            .ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task RefreshTokenAsync_WithNonExistentUser_ThrowsUnauthorizedException()
    {
        // Arrange
        Guid userId = Guid.NewGuid();
        const string username = "testuser";
        const string refreshToken = "valid-refresh-token";

        List<Claim> claims = new()
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        ClaimsIdentity claimsIdentity = new(claims);
        ClaimsPrincipal principal = new(claimsIdentity);

        _tokenInfraMock
            .Setup(x => x.ValidateJwtAsync(refreshToken, It.IsAny<string>()))
            .ReturnsAsync(principal);

        _refreshTokenRepositoryMock
            .Setup(x => x.GetByTokenAsync(refreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                new RefreshToken { UserAccountId = userId, Expiry = DateTime.UtcNow.AddDays(1) }
            );

        _userManagerMock
            .Setup(x => x.FindByIdAsync(userId.ToString()))
            .ReturnsAsync((ApplicationUser?)null);

        // Act & Assert
        await FluentActions
            .Invoking(async () => await _tokenService.RefreshTokenAsync(refreshToken))
            .Should()
            .ThrowAsync<UnauthorizedException>()
            .WithMessage("*User account not found*");
    }
}
