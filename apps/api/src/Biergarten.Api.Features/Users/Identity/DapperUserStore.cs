using System.Data.Common;
using Biergarten.Api.Features.Common;
using Biergarten.Data;
using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;

namespace Biergarten.Api.Features.Users.Identity;

/// <summary>Implements the ASP.NET Core Identity stores with Dapper.</summary>
/// <remarks>
///     The store uses the <c>Auth.UserAccount</c>, <c>Auth.UserCredential</c> and
///     <c>Auth.UserVerification</c> tables. The store calculates normalized names and emails and
///     does not save them, because the unique indexes ignore case.
/// </remarks>
public sealed class DapperUserStore(ISqlConnectionFactory connectionFactory)
    : DapperRepository(connectionFactory),
        IUserStore<ApplicationUser>,
        IUserPasswordStore<ApplicationUser>,
        IUserEmailStore<ApplicationUser>
{
    private const string SelectUserSql = """
        SELECT UserAccountID AS Id, Username AS UserName, FirstName, LastName, Email, DateOfBirth,
            RowVersion
        FROM Auth.UserAccount
        """;

    /// <remarks>
    ///     There is nothing to release. Each method opens and disposes its own connection.
    /// </remarks>
    public void Dispose() { }

    /// <inheritdoc />
    public Task<string> GetUserIdAsync(ApplicationUser user, CancellationToken cancellationToken) =>
        Task.FromResult(user.Id.ToString());

    /// <inheritdoc />
    public Task<string?> GetUserNameAsync(
        ApplicationUser user,
        CancellationToken cancellationToken
    ) => Task.FromResult<string?>(user.UserName);

    /// <inheritdoc />
    public Task SetUserNameAsync(
        ApplicationUser user,
        string? userName,
        CancellationToken cancellationToken
    )
    {
        user.UserName = userName ?? string.Empty;
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<string?> GetNormalizedUserNameAsync(
        ApplicationUser user,
        CancellationToken cancellationToken
    ) => Task.FromResult(user.NormalizedUserName);

    /// <inheritdoc />
    public Task SetNormalizedUserNameAsync(
        ApplicationUser user,
        string? normalizedName,
        CancellationToken cancellationToken
    )
    {
        user.NormalizedUserName = normalizedName;
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Inserts the account and its first credential in one SQL batch and one transaction.
    ///     <see cref="UserManager{TUser}" /> makes sure that the username and email are unique
    ///     before this call. Thus, a duplicate key occurs only when two registrations run at the
    ///     same time.
    /// </remarks>
    public async Task<IdentityResult> CreateAsync(
        ApplicationUser user,
        CancellationToken cancellationToken
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            (user.Id, user.RowVersion) = await connection.QuerySingleAsync<(Guid, byte[])>(
                new CommandDefinition(
                    """
                    SET XACT_ABORT ON;
                    BEGIN TRAN;

                    DECLARE @Created TABLE (
                        UserAccountID UNIQUEIDENTIFIER NOT NULL,
                        RowVersion BINARY(8) NOT NULL
                    );

                    INSERT INTO Auth.UserAccount (Username, FirstName, LastName, DateOfBirth, Email)
                    OUTPUT INSERTED.UserAccountID, INSERTED.RowVersion INTO @Created
                    VALUES (@UserName, @FirstName, @LastName, @DateOfBirth, @Email);

                    INSERT INTO Auth.UserCredential (UserAccountId, Hash)
                    SELECT UserAccountID, @Hash FROM @Created;

                    COMMIT;

                    SELECT UserAccountID, RowVersion FROM @Created;
                    """,
                    new
                    {
                        user.UserName,
                        user.FirstName,
                        user.LastName,
                        user.DateOfBirth,
                        user.Email,
                        Hash = user.PasswordHash,
                    },
                    cancellationToken: cancellationToken
                )
            );
        }
        catch (SqlException ex) when (IsDuplicateKeyViolation(ex))
        {
            // XACT_ABORT already rolled back the batch.
            return IdentityResult.Failed(
                new IdentityError
                {
                    Code = "DuplicateUserName",
                    Description = "Username or email already exists.",
                }
            );
        }

        return IdentityResult.Success;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Saves the profile fields and makes <c>Auth.UserVerification</c> agree with
    ///     <see cref="ApplicationUser.EmailConfirmed" />. If the value is <see langword="true" />
    ///     and there is no verification row, the batch inserts one. If the value is
    ///     <see langword="false" />, the batch removes the row.
    ///     <see cref="UserManager{TUser}.SetEmailAsync" /> sets the value to
    ///     <see langword="false" /> when the email changes.
    /// </remarks>
    public async Task<IdentityResult> UpdateAsync(
        ApplicationUser user,
        CancellationToken cancellationToken
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            // The UPDATE takes an exclusive lock on the account row first, and an account delete
            // also starts there. Thus, updates of one account run one at a time, and two
            // confirmations cannot both insert a verification row. UserManager can call this method
            // more than one time with one object, so the user gets the new row version.
            user.RowVersion = await connection.QuerySingleAsync<byte[]>(
                new CommandDefinition(
                    """
                    SET XACT_ABORT ON;
                    BEGIN TRAN;

                    DECLARE @Updated TABLE (RowVersion BINARY(8) NOT NULL);

                    UPDATE Auth.UserAccount
                    SET Username = @UserName, FirstName = @FirstName, LastName = @LastName,
                        Email = @Email, DateOfBirth = @DateOfBirth, UpdatedAt = GETDATE()
                    OUTPUT INSERTED.RowVersion INTO @Updated
                    WHERE UserAccountID = @Id AND RowVersion = @RowVersion;

                    IF @@ROWCOUNT = 0
                    BEGIN
                        IF NOT EXISTS (SELECT 1 FROM Auth.UserAccount WHERE UserAccountID = @Id)
                            THROW 50404, 'User not found.', 1;
                        THROW 50409, 'Account was modified by another request. Reload and try again.', 1;
                    END;

                    IF @EmailConfirmed = 1
                    BEGIN
                        IF NOT EXISTS (
                            SELECT 1 FROM Auth.UserVerification WITH (UPDLOCK, HOLDLOCK)
                            WHERE UserAccountID = @Id
                        )
                            INSERT INTO Auth.UserVerification (UserAccountId, VerificationDateTime)
                            VALUES (@Id, GETDATE());
                    END
                    ELSE
                        DELETE FROM Auth.UserVerification WHERE UserAccountID = @Id;

                    COMMIT;

                    SELECT RowVersion FROM @Updated;
                    """,
                    new
                    {
                        user.Id,
                        user.UserName,
                        user.FirstName,
                        user.LastName,
                        user.Email,
                        user.DateOfBirth,
                        user.EmailConfirmed,
                        user.RowVersion,
                    },
                    cancellationToken: cancellationToken
                )
            );
        }
        catch (SqlException ex) when (IsDuplicateKeyViolation(ex))
        {
            // UserManager makes sure that the names are unique before this call. Thus, this error
            // occurs only when two requests use the same username or email at the same time.
            return IdentityResult.Failed(
                new IdentityError
                {
                    Code = "DuplicateUserName",
                    Description = "Username or email already exists.",
                }
            );
        }
        catch (SqlException ex)
            when (SqlWriteErrors.TryTranslate(ex, out Exception? domainException))
        {
            throw domainException;
        }

        return IdentityResult.Success;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     Deletes the account row with its likes, ratings and follows in one transaction. The
    ///     delete succeeds only if the row still has the <see cref="ApplicationUser.RowVersion" />
    ///     of the read. <c>ON DELETE CASCADE</c> removes the credentials, the verification, the
    ///     profile and its avatars.
    ///     <para>
    ///         Posts, comments and photos use <c>ON DELETE NO ACTION</c>, so an account that has
    ///         them cannot be deleted. In that case the transaction rolls back and the method
    ///         returns a failed <see cref="IdentityResult" />.
    ///     </para>
    ///     <para>
    ///         The batch locks the account row, the liked and rated brewery rows, the liked and
    ///         rated beer rows, and then the child rows. See <c>docs/web/write-design.md</c>, D6.
    ///     </para>
    /// </remarks>
    public async Task<IdentityResult> DeleteAsync(
        ApplicationUser user,
        CancellationToken cancellationToken
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            // Lock order: account, breweries, beers, then the child rows. XLOCK keeps the account
            // row locked until COMMIT. The like and rating writers lock that row first, so they
            // wait. The shared locks on the liked and rated posts make a brewery or beer delete
            // wait, because that delete cascades to the same child rows. FORCESEEK limits the locks
            // to the rows of this account. A follow by a different user locks only the account of
            // that user. HOLDLOCK on each follow delete locks the key range of this account, so a
            // new follow cannot cause error 547.
            await connection.ExecuteAsync(
                new CommandDefinition(
                    """
                    SET XACT_ABORT ON;
                    BEGIN TRAN;

                    IF NOT EXISTS (
                        SELECT 1 FROM Auth.UserAccount WITH (XLOCK, HOLDLOCK)
                        WHERE UserAccountID = @Id AND RowVersion = @RowVersion
                    )
                    BEGIN
                        IF NOT EXISTS (SELECT 1 FROM Auth.UserAccount WHERE UserAccountID = @Id)
                            THROW 50404, 'User not found.', 1;
                        THROW 50409, 'Account was modified by another request. Reload and try again.', 1;
                    END;

                    DECLARE @Locked INT;

                    SELECT @Locked = COUNT(*)
                    FROM Brewery.BreweryPost AS b WITH (FORCESEEK, HOLDLOCK)
                    WHERE b.BreweryPostID IN (
                        SELECT BreweryPostID FROM Brewery.BreweryPostLike WHERE LikedByID = @Id
                        UNION ALL
                        SELECT BreweryPostID FROM Brewery.BreweryPostRating WHERE RatedByID = @Id
                    );

                    SELECT @Locked = COUNT(*)
                    FROM Beer.BeerPost AS b WITH (FORCESEEK, HOLDLOCK)
                    WHERE b.BeerPostID IN (
                        SELECT BeerPostID FROM Beer.BeerPostLike WHERE LikedByID = @Id
                        UNION ALL
                        SELECT BeerPostID FROM Beer.BeerPostRating WHERE RatedByID = @Id
                    );

                    DELETE l FROM Beer.BeerPostLike AS l WITH (FORCESEEK)
                    WHERE l.LikedByID = @Id;

                    DELETE r FROM Beer.BeerPostRating AS r WITH (FORCESEEK)
                    WHERE r.RatedByID = @Id;

                    DELETE l FROM Brewery.BreweryPostLike AS l WITH (FORCESEEK)
                    WHERE l.LikedByID = @Id;

                    DELETE r FROM Brewery.BreweryPostRating AS r WITH (FORCESEEK)
                    WHERE r.RatedByID = @Id;

                    DELETE FROM Social.UserFollow WITH (HOLDLOCK) WHERE UserAccountID = @Id;

                    DELETE FROM Social.UserFollow WITH (HOLDLOCK) WHERE FollowingID = @Id;

                    DELETE FROM Auth.UserAccount WHERE UserAccountID = @Id;

                    COMMIT;
                    """,
                    new { user.Id, user.RowVersion },
                    cancellationToken: cancellationToken
                )
            );
        }
        catch (SqlException ex) when (IsForeignKeyViolation(ex))
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Code = "AccountHasDependentRecords",
                    Description =
                        "Account cannot be deleted because other records still reference it.",
                }
            );
        }
        catch (SqlException ex)
            when (SqlWriteErrors.TryTranslate(ex, out Exception? domainException))
        {
            throw domainException;
        }

        return IdentityResult.Success;
    }

    /// <inheritdoc />
    public async Task<ApplicationUser?> FindByIdAsync(
        string userId,
        CancellationToken cancellationToken
    )
    {
        if (!Guid.TryParse(userId, out Guid id))
            return null;

        await using DbConnection connection = await CreateConnection(cancellationToken);
        ApplicationUser? user = await connection.QueryFirstOrDefaultAsync<ApplicationUser>(
            new CommandDefinition(
                $"{SelectUserSql} WHERE UserAccountID = @Id",
                new { Id = id },
                cancellationToken: cancellationToken
            )
        );

        if (user != null)
            await HydrateAsync(connection, user, cancellationToken);

        return user;
    }

    /// <inheritdoc />
    public async Task<ApplicationUser?> FindByNameAsync(
        string normalizedUserName,
        CancellationToken cancellationToken
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        ApplicationUser? user = await connection.QueryFirstOrDefaultAsync<ApplicationUser>(
            new CommandDefinition(
                $"{SelectUserSql} WHERE Username = @UserName",
                new { UserName = normalizedUserName },
                cancellationToken: cancellationToken
            )
        );

        if (user != null)
            await HydrateAsync(connection, user, cancellationToken);

        return user;
    }

    /// <inheritdoc />
    /// <remarks>
    ///     For an existing account, one transaction revokes the previous <c>Auth.UserCredential</c>
    ///     rows and inserts the new hash. During registration, <see cref="UserManager{TUser}" />
    ///     calls this method before the account has an ID. In that case the method sets only the
    ///     hash in memory, and <see cref="CreateAsync" /> writes the first credential.
    /// </remarks>
    public async Task SetPasswordHashAsync(
        ApplicationUser user,
        string? passwordHash,
        CancellationToken cancellationToken
    )
    {
        string? previousHash = user.PasswordHash;
        user.PasswordHash = passwordHash;

        if (user.Id == Guid.Empty || passwordHash == null || passwordHash == previousHash)
            return;

        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            // No key identifies the active credential, so the batch locks the account row. Thus,
            // two password changes run one at a time and the account keeps one active credential.
            // An account delete cascades to the credentials and also starts at the account row.
            await connection.ExecuteAsync(
                new CommandDefinition(
                    """
                    SET XACT_ABORT ON;
                    BEGIN TRAN;

                    IF NOT EXISTS (
                        SELECT 1 FROM Auth.UserAccount WITH (UPDLOCK, HOLDLOCK)
                        WHERE UserAccountID = @UserAccountId
                    )
                        THROW 50404, 'User not found.', 1;

                    UPDATE Auth.UserCredential
                    SET RevokedAt = GETDATE()
                    WHERE UserAccountId = @UserAccountId AND RevokedAt IS NULL;

                    INSERT INTO Auth.UserCredential (UserAccountId, Hash)
                    VALUES (@UserAccountId, @Hash);

                    COMMIT;
                    """,
                    new { UserAccountId = user.Id, Hash = passwordHash },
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

    /// <inheritdoc />
    public Task<string?> GetPasswordHashAsync(
        ApplicationUser user,
        CancellationToken cancellationToken
    ) => Task.FromResult(user.PasswordHash);

    /// <inheritdoc />
    public Task<bool> HasPasswordAsync(ApplicationUser user, CancellationToken cancellationToken) =>
        Task.FromResult(user.PasswordHash != null);

    /// <inheritdoc />
    public Task SetEmailAsync(
        ApplicationUser user,
        string? email,
        CancellationToken cancellationToken
    )
    {
        user.Email = email ?? string.Empty;
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<string?> GetEmailAsync(ApplicationUser user, CancellationToken cancellationToken) =>
        Task.FromResult<string?>(user.Email);

    /// <inheritdoc />
    public Task<bool> GetEmailConfirmedAsync(
        ApplicationUser user,
        CancellationToken cancellationToken
    ) => Task.FromResult(user.EmailConfirmed);

    /// <inheritdoc />
    public Task SetEmailConfirmedAsync(
        ApplicationUser user,
        bool confirmed,
        CancellationToken cancellationToken
    )
    {
        user.EmailConfirmed = confirmed;
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async Task<ApplicationUser?> FindByEmailAsync(
        string normalizedEmail,
        CancellationToken cancellationToken
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);
        ApplicationUser? user = await connection.QueryFirstOrDefaultAsync<ApplicationUser>(
            new CommandDefinition(
                $"{SelectUserSql} WHERE Email = @Email",
                new { Email = normalizedEmail },
                cancellationToken: cancellationToken
            )
        );

        if (user != null)
            await HydrateAsync(connection, user, cancellationToken);

        return user;
    }

    /// <inheritdoc />
    public Task<string?> GetNormalizedEmailAsync(
        ApplicationUser user,
        CancellationToken cancellationToken
    ) => Task.FromResult(user.NormalizedEmail);

    /// <inheritdoc />
    public Task SetNormalizedEmailAsync(
        ApplicationUser user,
        string? normalizedEmail,
        CancellationToken cancellationToken
    )
    {
        user.NormalizedEmail = normalizedEmail;
        return Task.CompletedTask;
    }

    /// <summary>Reads the active password hash and the verification status into a user.</summary>
    private static async Task HydrateAsync(
        DbConnection connection,
        ApplicationUser user,
        CancellationToken cancellationToken
    )
    {
        user.PasswordHash = await connection.ExecuteScalarAsync<string?>(
            new CommandDefinition(
                """
                SELECT Hash
                FROM Auth.UserCredential
                WHERE UserAccountId = @UserAccountId
                  AND RevokedAt IS NULL
                  AND Expiry > SYSUTCDATETIME()
                """,
                new { UserAccountId = user.Id },
                cancellationToken: cancellationToken
            )
        );

        int? verified = await connection.ExecuteScalarAsync<int?>(
            new CommandDefinition(
                """
                SELECT TOP 1 1
                FROM Auth.UserVerification
                WHERE UserAccountID = @UserAccountId
                """,
                new { UserAccountId = user.Id },
                cancellationToken: cancellationToken
            )
        );
        user.EmailConfirmed = verified.HasValue;
    }

    /// <summary>
    ///     Returns <see langword="true" /> for a duplicate key violation (SQL Server error 2601 or
    ///     2627).
    /// </summary>
    private static bool IsDuplicateKeyViolation(SqlException ex) => ex.Number is 2601 or 2627;

    /// <summary>
    ///     Returns <see langword="true" /> for a foreign key violation (SQL Server error 547).
    /// </summary>
    private static bool IsForeignKeyViolation(SqlException ex) => ex.Number == 547;
}
