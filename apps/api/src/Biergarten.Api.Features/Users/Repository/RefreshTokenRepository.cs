using System.Data.Common;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.Common;
using Biergarten.Api.Features.Users.Identity;
using Biergarten.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Biergarten.Api.Features.Users.Repository;

/// <summary>Dapper-based implementation of <see cref="IRefreshTokenRepository" />.</summary>
public class RefreshTokenRepository(
    ISqlConnectionFactory connectionFactory,
    IRefreshTokenHasher refreshTokenHasher
) : DapperRepository(connectionFactory), IRefreshTokenRepository
{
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

        try
        {
            // An account delete cascades to its tokens, so the batch locks the account row first,
            // as the cascade does. The shared lock lets rotations of different tokens run at the
            // same time; the UPDATE's lock on the old token row makes a reuse wait and then fail.
            // A missing account is an invalid token (401), not 404.
            newToken.UserRefreshTokenId = await connection.ExecuteScalarAsync<Guid>(
                new CommandDefinition(
                    """
                    SET XACT_ABORT ON;
                    BEGIN TRAN;

                    IF NOT EXISTS (
                        SELECT 1 FROM Auth.UserAccount WITH (HOLDLOCK)
                        WHERE UserAccountID = @UserAccountId
                    )
                        THROW 50401, 'Refresh token is invalid, expired, or has already been used', 1;

                    UPDATE Auth.UserRefreshToken
                    SET RevokedAt = SYSUTCDATETIME()
                    WHERE UserRefreshTokenID = @OldUserRefreshTokenId
                      AND UserAccountID = @UserAccountId
                      AND RevokedAt IS NULL
                      AND Expiry > SYSUTCDATETIME();

                    IF @@ROWCOUNT <> 1
                        THROW 50401, 'Refresh token is invalid, expired, or has already been used', 1;

                    DECLARE @Inserted TABLE (UserRefreshTokenID UNIQUEIDENTIFIER NOT NULL);

                    INSERT INTO Auth.UserRefreshToken (UserAccountID, Hash)
                    OUTPUT INSERTED.UserRefreshTokenID INTO @Inserted
                    VALUES (@UserAccountId, @Hash);

                    COMMIT;

                    SELECT UserRefreshTokenID FROM @Inserted;
                    """,
                    new
                    {
                        OldUserRefreshTokenId = oldToken.UserRefreshTokenId,
                        newToken.UserAccountId,
                        newToken.Hash,
                    },
                    cancellationToken: cancellationToken
                )
            );
        }
        catch (SqlException ex)
            when (SqlWriteErrors.TryTranslate(ex, out Exception? domainException))
        {
            throw domainException;
        }
    }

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
