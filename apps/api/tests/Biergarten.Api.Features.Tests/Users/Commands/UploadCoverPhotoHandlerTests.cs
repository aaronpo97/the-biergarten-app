using AwesomeAssertions;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.PhotoUpload.Commands.UploadPhoto;
using Biergarten.Api.Features.Users.Commands.Profile.UploadCoverPhoto;
using Biergarten.Api.Features.Users.Repository;
using MediatR;
using Microsoft.AspNetCore.Http;
using Moq;

namespace Biergarten.Api.Features.Tests.Users.Commands;

public class UploadCoverPhotoHandlerTests
{
    private readonly UploadCoverPhotoHandler _handler;
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly Mock<IUserProfileRepository> _profileRepoMock = new();

    public UploadCoverPhotoHandlerTests()
    {
        _handler = new UploadCoverPhotoHandler(_mediatorMock.Object, _profileRepoMock.Object);
    }

    private static IFormFile CreateCoverFile()
    {
        MemoryStream stream = new(new byte[2048]);
        return new FormFile(stream, 0, stream.Length, "file", "cover.png")
        {
            Headers = new HeaderDictionary { ["Content-Type"] = "image/png" },
        };
    }

    private void SetUpUpload(Guid photoId) =>
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<UploadPhotoCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(photoId);

    [Fact]
    public async Task Handle_UploadsUnderTheAccountsCoverPrefix()
    {
        Guid userAccountId = Guid.NewGuid();
        Guid photoId = Guid.NewGuid();
        SetUpUpload(photoId);

        Guid result = await _handler.Handle(
            new UploadCoverPhotoCommand(userAccountId, CreateCoverFile()),
            CancellationToken.None
        );

        result.Should().Be(photoId);
        _mediatorMock.Verify(
            m =>
                m.Send(
                    It.Is<UploadPhotoCommand>(c =>
                        c.UploadedById == userAccountId && c.Key == $"covers/{userAccountId}"
                    ),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_SavesTheCoverPhoto_AgainstTheAccountsProfile()
    {
        Guid userAccountId = Guid.NewGuid();
        Guid profileId = Guid.NewGuid();
        Guid photoId = Guid.NewGuid();
        SetUpUpload(photoId);
        _profileRepoMock
            .Setup(r => r.GetProfileIdAsync(userAccountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(profileId);

        await _handler.Handle(
            new UploadCoverPhotoCommand(userAccountId, CreateCoverFile()),
            CancellationToken.None
        );

        _profileRepoMock.Verify(
            r =>
                r.SaveCoverPhotoAsync(
                    It.Is<UserCoverPhoto>(c =>
                        c.UserProfileId == profileId
                        && c.PhotoId == photoId
                        && c.UserCoverPhotoId != Guid.Empty
                    ),
                    It.IsAny<CancellationToken>()
                ),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_Throws_WhenTheAccountHasNoProfile()
    {
        Guid userAccountId = Guid.NewGuid();
        SetUpUpload(Guid.NewGuid());
        _profileRepoMock
            .Setup(r => r.GetProfileIdAsync(userAccountId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new NotFoundException("No user profile found"));

        Func<Task> act = async () =>
            await _handler.Handle(
                new UploadCoverPhotoCommand(userAccountId, CreateCoverFile()),
                CancellationToken.None
            );

        await act.Should().ThrowAsync<NotFoundException>();
        _profileRepoMock.Verify(
            r => r.SaveCoverPhotoAsync(It.IsAny<UserCoverPhoto>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
    }
}
