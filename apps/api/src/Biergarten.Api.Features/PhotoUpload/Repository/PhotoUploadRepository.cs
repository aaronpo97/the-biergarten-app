using System.Data.Common;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.Common;
using Biergarten.Data;
using Dapper;
using Microsoft.Data.SqlClient;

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
        await using DbConnection connection = await CreateConnection(cancellationToken);

        try
        {
            // The foreign key checks the user in the same statement as the INSERT, so no lock is
            // needed. Error 547 is re-raised when the user exists.
            await connection.ExecuteAsync(
                new CommandDefinition(
                    """
                    SET XACT_ABORT ON;

                    BEGIN TRY
                        INSERT INTO Media.Photo (PhotoID, Hyperlink, UploadedByID)
                        VALUES (@PhotoId, @Hyperlink, @UploadedById);
                    END TRY
                    BEGIN CATCH
                        IF ERROR_NUMBER() = 547 AND NOT EXISTS (
                            SELECT 1 FROM Auth.UserAccount WHERE UserAccountID = @UploadedById
                        )
                            THROW 50404, 'User not found.', 1;
                        THROW;
                    END CATCH;
                    """,
                    new
                    {
                        photo.PhotoId,
                        photo.Hyperlink,
                        photo.UploadedById,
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
}
