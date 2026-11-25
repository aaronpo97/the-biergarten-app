using System.Data.Common;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Users.Identity;
using Biergarten.Data;
using Dapper;

namespace Biergarten.Api.Features.Users.Repository;

/// <summary>Dapper-based implementation of <see cref="IRefreshTokenRepository" />.</summary>
public class RefreshTokenRepository(
    ISqlConnectionFactory connectionFactory,
    IRefreshTokenHasher refreshTokenHasher
) : DapperRepository(connectionFactory), IRefreshTokenRepository
{
    private const string InvalidTokenMessage =
        "Refresh token is invalid, expired, or has already been used";

    /// <inheritdoc />
    public async Task<RefreshToken?> GetByTokenAsync(
        string token,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        return await connection.QueryFirstOrDefaultAsync<RefreshToken>(
            new CommandDefinition(
                """
                SELECT UserRefreshTokenID, UserAccountID, CreatedAt, Expiry, Hash, RevokedAt, RowVersion
                FROM Auth.UserRefreshToken
                WHERE Hash = @Hash AND RevokedAt IS NULL AND Expiry > SYSUTCDATETIME()
                """,
                new { Hash = refreshTokenHasher.Hash(token) },
                cancellationToken: cancellationToken
            )
        );
    }

    /// <inheritdoc />
    public async Task AddAsync(
        RefreshToken refreshToken,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        refreshToken.UserRefreshTokenId = await InsertRowAsync(
            connection,
            null,
            refreshToken,
            cancellationToken
        );
    }

    /// <inheritdoc />
    public async Task RotateAsync(
        RefreshToken oldToken,
        RefreshToken newToken,
        CancellationToken cancellationToken = default
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        await using DbTransaction transaction = await connection.BeginTransactionAsync(
            cancellationToken
        );

        try
        {
            int affectedRows = await RevokeRowAsync(
                connection,
                transaction,
                oldToken.UserRefreshTokenId,
                cancellationToken
            );
            if (affectedRows != 1)
                throw new UnauthorizedException(InvalidTokenMessage);

            newToken.UserRefreshTokenId = await InsertRowAsync(
                connection,
                transaction,
                newToken,
                cancellationToken
            );

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await RollbackQuietlyAsync(transaction);
            throw;
        }
    }

    /// <summary>Marks the row identified by <paramref name="userRefreshTokenId" /> as revoked.</summary>
    /// <returns>The number of rows affected: 1 if it was active, 0 otherwise.</returns>
    private static async Task<int> RevokeRowAsync(
        DbConnection connection,
        DbTransaction? transaction,
        Guid userRefreshTokenId,
        CancellationToken cancellationToken
    ) =>
        await connection.ExecuteAsync(
            new CommandDefinition(
                """
                UPDATE Auth.UserRefreshToken
                SET RevokedAt = SYSUTCDATETIME()
                WHERE UserRefreshTokenID = @UserRefreshTokenId AND RevokedAt IS NULL
                """,
                new { UserRefreshTokenId = userRefreshTokenId },
                transaction,
                cancellationToken: cancellationToken
            )
        );

    /// <summary>Inserts <paramref name="refreshToken" /> and returns the generated ID.</summary>
    private static async Task<Guid> InsertRowAsync(
        DbConnection connection,
        DbTransaction? transaction,
        RefreshToken refreshToken,
        CancellationToken cancellationToken
    ) =>
        await connection.ExecuteScalarAsync<Guid>(
            new CommandDefinition(
                """
                INSERT INTO Auth.UserRefreshToken (UserAccountID, Hash)
                OUTPUT INSERTED.UserRefreshTokenID
                VALUES (@UserAccountId, @Hash);
                """,
                new { refreshToken.UserAccountId, refreshToken.Hash },
                transaction,
                cancellationToken: cancellationToken
            )
        );
}
