using System.Data.Common;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Data;
using Dapper;

namespace Biergarten.Api.Features.PhotoUpload.Repository;

/// <summary>
///     Defines persistence operations for uploaded photos.
/// </summary>
public interface IPhotoUploadRepository
{
    /// <summary>
    ///     Creates a photo record for an uploaded file.
    /// </summary>
    /// <exception cref="Biergarten.Api.Domain.Exceptions.NotFoundException">
    ///     Thrown if the uploading user cannot be found.
    /// </exception>
    Task CreateAsync(Photo photo, CancellationToken cancellationToken);
}

/// <summary>
///     Implements photo persistence with Dapper.
/// </summary>
public class PhotoUploadRepository(ISqlConnectionFactory connectionFactory)
    : DapperRepository(connectionFactory),
        IPhotoUploadRepository
{
    /// <inheritdoc />
    public async Task CreateAsync(Photo photo, CancellationToken cancellationToken)
    {
        await using DbConnection connection = await CreateConnection();
        await using DbTransaction transaction = await connection.BeginTransactionAsync(
            cancellationToken
        );

        try
        {
            bool userExists =
                await connection.ExecuteScalarAsync<int?>(
                    new CommandDefinition(
                        """
                                    SELECT 1
                                    FROM
                                        Auth.UserAccount
                                    WHERE
                                        UserAccountID = @UploadedById
                        """,
                        new { photo.UploadedById },
                        transaction
                    )
                )
                is not null;

            if (!userExists)
                throw new NotFoundException("User not found.");

            await connection.ExecuteAsync(
                new CommandDefinition(
                    """
                    INSERT INTO Media.Photo (PhotoID, Hyperlink, UploadedByID)
                    VALUES (@PhotoId, @Hyperlink, @UploadedById)
                    """,
                    new
                    {
                        photo.PhotoId,
                        photo.Hyperlink,
                        photo.UploadedById,
                    },
                    transaction
                )
            );

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await RollbackQuietlyAsync(transaction);
            throw;
        }
    }
}
