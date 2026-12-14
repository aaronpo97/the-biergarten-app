using System.Data.Common;
using Biergarten.Api.Features.Common;
using Biergarten.Data;
using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;

namespace Biergarten.Api.Features.Users.Identity;

/// <summary>
///     Dapper-based implementation of the ASP.NET Core Identity store interfaces consumed by
///     <see cref="UserManager{TUser}" />, persisting against the existing <c>Auth.UserAccount</c>,
///     <c>Auth.UserCredential</c>, and <c>Auth.UserVerification</c> tables. No EF Core is used, and
///     no schema changes were required: normalized name/email are computed on the fly rather than
///     persisted (the existing unique indexes are already case-insensitive under SQL Server's
///     default collation).
/// </summary>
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
    ///    No unmanaged resources to release; each method opens and disposes its own connection.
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
    ///     Inserts the account and its initial credential in one SQL batch and one transaction.
    ///     <see cref="UserManager{TUser}" /> already checks username/email uniqueness before
    ///     calling this method, so the duplicate-key branch here only guards against a genuine race
    ///     between two concurrent registrations.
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
            // XACT_ABORT has already rolled back the batch.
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
    ///     Persists profile field changes and keeps <c>Auth.UserVerification</c> in sync with
    ///     <see cref="ApplicationUser.EmailConfirmed" />: a row is inserted (idempotently, matching
    ///     the previous <c>AuthRepository.ConfirmUserAccountAsync</c> behavior) when
    ///     <see langword="true" />, and removed when <see langword="false" /> -- notably after
    ///     <see cref="UserManager{TUser}.SetEmailAsync" /> resets confirmation on an email change.
    /// </remarks>
    public async Task<IdentityResult> UpdateAsync(
        ApplicationUser user,
        CancellationToken cancellationToken
    )
    {
        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            // The UPDATE takes an exclusive lock on the account row first, which is also where an
            // account delete starts its cascade. That lock makes two updates of one account run
            // one at a time, so two confirmations cannot both insert a verification row.
            // UserManager can call this more than once with one object, so the new row version
            // goes back onto the user.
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
            // UserManager checks uniqueness before this call, so this branch only guards against a
            // race between two requests that take the same username or email.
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
    ///     Removes the account's likes and ratings of beers and breweries (closed rows included), its
    ///     <c>Social.UserFollow</c> rows in both directions, and then the <c>Auth.UserAccount</c> row
    ///     in one transaction, if the account row still has the
    ///     <see cref="ApplicationUser.RowVersion" /> that the user was read with. The foreign keys from
    ///     <c>Auth.UserCredential</c>, <c>Auth.UserVerification</c>, and <c>Social.UserProfile</c>
    ///     cascade (<c>Social.UserAvatar</c> cascades transitively through
    ///     <c>Social.UserProfile</c> ). Posts, comments, and photos reference the account with
    ///     <c>ON DELETE NO ACTION</c> by design: while the account has any of those, the delete fails
    ///     with a foreign key violation, the whole transaction rolls back (likes, ratings and follows
    ///     stay), and the violation is surfaced as a failed <see cref="IdentityResult" />.
    ///     <para>
    ///         The batch locks in one order: the account row, the liked and rated brewery rows, the
    ///         liked and rated beer rows, and then the child rows. See
    ///         <c>docs/web/write-design.md</c>, D6.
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
            // Lock order: account, breweries, beers, then the child rows. XLOCK holds the account
            // row until COMMIT, and the like and rating writers lock that row first, so they wait.
            // The shared locks on the liked and rated posts make a brewery or beer delete, which
            // cascades from the post to the same child rows, wait as well. FORCESEEK on the
            // parent reads and on the like and rating deletes limits their locks to this
            // account's rows. A follow by another user locks its own account only, so HOLDLOCK on
            // each follow delete (one index seek) keeps this account's key range locked and a
            // concurrent follow cannot make the account delete fail with error 547.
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
    ///     For an existing account (<see cref="ApplicationUser.Id" /> already assigned), rotates
    ///     the credential transactionally -- revoking the previous <c>Auth.UserCredential</c>
    ///     row(s) and inserting the new hash -- mirroring the previous
    ///     <c>AuthRepository.RotateCredentialAsync</c> behavior. During registration
    ///     <see cref="UserManager{TUser}" /> calls this before the account has an ID (i.e. before
    ///     <see cref="CreateAsync" /> runs); in that case only the in-memory hash is set, and
    ///     <see cref="CreateAsync" /> writes the initial credential itself as part of its own
    ///     transaction.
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
            // No key identifies the active credential, so the account row is the lock that makes
            // two password changes run one at a time and keeps one active credential. An account
            // delete cascades to its credentials and also starts at the account row.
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

    /// <summary>
    ///    Loads the active credential hash and verification status onto a freshly queried user.
    /// </summary>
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
    ///    Determines whether a <see cref="SqlException" /> is a duplicate key violation (SQL Server
    ///    error 2601 or 2627).
    /// </summary>
    private static bool IsDuplicateKeyViolation(SqlException ex) => ex.Number is 2601 or 2627;

    /// <summary>
    ///    Determines whether a <see cref="SqlException" /> is a foreign key constraint violation
    ///    (SQL Server error 547).
    /// </summary>
    private static bool IsForeignKeyViolation(SqlException ex) => ex.Number == 547;
}
