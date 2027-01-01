using AwesomeAssertions;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Users.Identity;
using Biergarten.Api.Features.Users.Repository;
using Biergarten.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;

namespace Biergarten.Api.Specs.Persistence;

/// <summary>
///     Runs the account and refresh-token write batches against the live database, for the
///     failures that the API handlers cannot reach because they read the row first.
/// </summary>
public sealed class UserWriteBatchTests : IAsyncDisposable
{
    private readonly TestApiFactory _factory = new();

    public ValueTask DisposeAsync() => _factory.DisposeAsync();

    [Fact]
    public async Task UpdateAsync_WithStaleRowVersion_ThrowsConflictException()
    {
        using IServiceScope scope = _factory.Services.CreateScope();
        DapperUserStore store = scope.ServiceProvider.GetRequiredService<DapperUserStore>();
        ApplicationUser created = await CreateUserAsync(store);
        ApplicationUser first = (
            await store.FindByIdAsync(created.Id.ToString(), TestContext.Current.CancellationToken)
        )!;
        ApplicationUser second = (
            await store.FindByIdAsync(created.Id.ToString(), TestContext.Current.CancellationToken)
        )!;

        first.FirstName = "First";
        (await store.UpdateAsync(first, TestContext.Current.CancellationToken))
            .Succeeded.Should()
            .BeTrue();

        second.FirstName = "Second";
        Func<Task> act = () => store.UpdateAsync(second, TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<ConflictException>();
        (await store.FindByIdAsync(created.Id.ToString(), TestContext.Current.CancellationToken))!
            .FirstName.Should()
            .Be("First");
    }

    [Fact]
    public async Task UpdateAsync_CalledTwiceWithOneUser_Succeeds()
    {
        using IServiceScope scope = _factory.Services.CreateScope();
        DapperUserStore store = scope.ServiceProvider.GetRequiredService<DapperUserStore>();
        ApplicationUser user = await CreateUserAsync(store);

        user.FirstName = "Once";
        (await store.UpdateAsync(user, TestContext.Current.CancellationToken))
            .Succeeded.Should()
            .BeTrue();
        user.FirstName = "Twice";
        (await store.UpdateAsync(user, TestContext.Current.CancellationToken))
            .Succeeded.Should()
            .BeTrue();

        (await store.FindByIdAsync(user.Id.ToString(), TestContext.Current.CancellationToken))!
            .FirstName.Should()
            .Be("Twice");
    }

    [Fact]
    public async Task UpdateAsync_ForMissingAccount_ThrowsNotFoundException()
    {
        using IServiceScope scope = _factory.Services.CreateScope();
        DapperUserStore store = scope.ServiceProvider.GetRequiredService<DapperUserStore>();

        Func<Task> act = () =>
            store.UpdateAsync(MissingUser(), TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task DeleteAsync_WithStaleRowVersion_ThrowsConflictExceptionAndKeepsAccount()
    {
        using IServiceScope scope = _factory.Services.CreateScope();
        DapperUserStore store = scope.ServiceProvider.GetRequiredService<DapperUserStore>();
        ApplicationUser created = await CreateUserAsync(store);
        ApplicationUser stale = (
            await store.FindByIdAsync(created.Id.ToString(), TestContext.Current.CancellationToken)
        )!;

        created.FirstName = "Changed";
        (await store.UpdateAsync(created, TestContext.Current.CancellationToken))
            .Succeeded.Should()
            .BeTrue();

        Func<Task> act = () => store.DeleteAsync(stale, TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<ConflictException>();
        (await store.FindByIdAsync(created.Id.ToString(), TestContext.Current.CancellationToken))
            .Should()
            .NotBeNull();
    }

    [Fact]
    public async Task DeleteAsync_ForMissingAccount_ThrowsNotFoundException()
    {
        using IServiceScope scope = _factory.Services.CreateScope();
        DapperUserStore store = scope.ServiceProvider.GetRequiredService<DapperUserStore>();

        Func<Task> act = () =>
            store.DeleteAsync(MissingUser(), TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task SetPasswordHashAsync_ForMissingAccount_ThrowsNotFoundException()
    {
        using IServiceScope scope = _factory.Services.CreateScope();
        DapperUserStore store = scope.ServiceProvider.GetRequiredService<DapperUserStore>();

        Func<Task> act = () =>
            store.SetPasswordHashAsync(
                MissingUser(),
                "new-hash",
                TestContext.Current.CancellationToken
            );

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task RotateAsync_ForMissingAccount_ThrowsUnauthorizedException()
    {
        using IServiceScope scope = _factory.Services.CreateScope();
        IRefreshTokenRepository repository =
            scope.ServiceProvider.GetRequiredService<IRefreshTokenRepository>();
        Guid missingAccountId = Guid.NewGuid();

        Func<Task> act = () =>
            repository.RotateAsync(
                new RefreshToken
                {
                    UserRefreshTokenId = Guid.NewGuid(),
                    UserAccountId = missingAccountId,
                },
                new RefreshToken { UserAccountId = missingAccountId, Hash = NewHash() },
                TestContext.Current.CancellationToken
            );

        await act.Should().ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task RotateAsync_WithExpiredToken_ThrowsUnauthorizedExceptionAndKeepsToken()
    {
        using IServiceScope scope = _factory.Services.CreateScope();
        DapperUserStore store = scope.ServiceProvider.GetRequiredService<DapperUserStore>();
        IRefreshTokenRepository repository =
            scope.ServiceProvider.GetRequiredService<IRefreshTokenRepository>();
        ApplicationUser user = await CreateUserAsync(store);
        RefreshToken oldToken = new() { UserAccountId = user.Id, Hash = NewHash() };
        await repository.AddAsync(oldToken, TestContext.Current.CancellationToken);
        await ExpireAsync(oldToken.UserRefreshTokenId);

        Func<Task> act = () =>
            repository.RotateAsync(
                oldToken,
                new RefreshToken { UserAccountId = user.Id, Hash = NewHash() },
                TestContext.Current.CancellationToken
            );

        await act.Should().ThrowAsync<UnauthorizedException>();
        // The old token stays as it was, and the batch inserts no new token.
        (await CountTokensAsync(user.Id))
            .Should()
            .Be(1);
    }

    private static async Task<ApplicationUser> CreateUserAsync(DapperUserStore store)
    {
        string suffix = Guid.NewGuid().ToString("N")[..12];
        ApplicationUser user = new()
        {
            UserName = $"batch-{suffix}",
            Email = $"batch-{suffix}@example.com",
            FirstName = "Batch",
            LastName = "Test",
            DateOfBirth = new DateTime(1990, 1, 1),
            PasswordHash = NewHash(),
        };

        (await store.CreateAsync(user, TestContext.Current.CancellationToken))
            .Succeeded.Should()
            .BeTrue();
        return user;
    }

    private static ApplicationUser MissingUser() =>
        new()
        {
            Id = Guid.NewGuid(),
            UserName = "missing",
            Email = "missing@example.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            RowVersion = new byte[8],
        };

    private static string NewHash() => Guid.NewGuid().ToString("N");

    private async Task ExpireAsync(Guid userRefreshTokenId)
    {
        await using SqlConnection connection = await OpenConnectionAsync();
        await using SqlCommand command = connection.CreateCommand();
        command.CommandText = """
            UPDATE Auth.UserRefreshToken
            SET Expiry = DATEADD(MINUTE, -1, SYSUTCDATETIME())
            WHERE UserRefreshTokenID = @Id
            """;
        command.Parameters.AddWithValue("@Id", userRefreshTokenId);
        (await command.ExecuteNonQueryAsync(TestContext.Current.CancellationToken)).Should().Be(1);
    }

    /// <summary>Counts all refresh-token rows of the account.</summary>
    private async Task<int> CountTokensAsync(Guid userAccountId)
    {
        await using SqlConnection connection = await OpenConnectionAsync();
        await using SqlCommand command = connection.CreateCommand();
        command.CommandText = """
            SELECT COUNT(*) FROM Auth.UserRefreshToken
            WHERE UserAccountID = @UserAccountId
            """;
        command.Parameters.AddWithValue("@UserAccountId", userAccountId);
        return (int)(await command.ExecuteScalarAsync(TestContext.Current.CancellationToken))!;
    }

    private async Task<SqlConnection> OpenConnectionAsync()
    {
        SqlConnection connection = _factory
            .Services.GetRequiredService<ISqlConnectionFactory>()
            .CreateConnection();
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        return connection;
    }
}
