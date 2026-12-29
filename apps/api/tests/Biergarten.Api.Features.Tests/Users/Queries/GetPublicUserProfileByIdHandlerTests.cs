using AwesomeAssertions;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Domain.Exceptions;
using Biergarten.Api.Features.Users.Dtos;
using Biergarten.Api.Features.Users.Queries.GetPublicUserProfileById;
using Biergarten.Api.Features.Users.Repository;
using Biergarten.Storage;
using Moq;

namespace Biergarten.Api.Features.Tests.Users.Queries;

public class GetPublicUserProfileByIdHandlerTests
{
    private readonly GetPublicUserProfileByIdHandler _handler;
    private readonly Mock<IUserListRepository> _repoMock = new();
    private readonly Mock<IFileStorageProvider> _storageMock = new();

    public GetPublicUserProfileByIdHandlerTests()
    {
        _storageMock
            .Setup(s => s.GetPresignedUrl(It.IsAny<string>(), It.IsAny<TimeSpan>()))
            .Returns((string key, TimeSpan _) => $"https://storage.test/{key}?signed");

        _handler = new GetPublicUserProfileByIdHandler(_repoMock.Object, _storageMock.Object);
    }

    /// <summary>
    ///    Builds the city graph <c>UserListRepository</c> hangs off a located profile.
    /// </summary>
    private static City Portland(Guid cityId) =>
        new()
        {
            CityId = cityId,
            CityName = "Portland",
            StateProvince = new StateProvince
            {
                StateProvinceName = "Oregon",
                Iso31662 = "US-OR",
                Country = new Country { CountryName = "United States", Iso31661 = "US" },
            },
        };

    [Fact]
    public async Task Handle_ReturnsPublicProfile_WhenFound()
    {
        string avatarKey = $"avatars/{Guid.NewGuid()}/{Guid.NewGuid()}";
        string coverKey = $"covers/{Guid.NewGuid()}/{Guid.NewGuid()}";
        Guid cityId = Guid.NewGuid();
        UserAccount user = new()
        {
            UserAccountId = Guid.NewGuid(),
            Username = "test",
            FirstName = "Jane",
            LastName = "Doe",
            Email = "jane@example.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            CreatedAt = new DateTime(2024, 1, 1),
            UserProfile = new UserProfile
            {
                Biography = "Drinks lagers.",
                CityId = cityId,
                City = Portland(cityId),
            },
            UserAvatar = new UserAvatar { Photo = new Photo { Hyperlink = avatarKey } },
            UserCoverPhoto = new UserCoverPhoto { Photo = new Photo { Hyperlink = coverKey } },
            FollowerCount = 7,
            FollowingCount = 3,
        };
        _repoMock.Setup(r => r.GetByIdAsync(user.UserAccountId)).ReturnsAsync(user);

        PublicUserProfileDto result = await _handler.Handle(
            new GetPublicUserProfileByIdQuery(user.UserAccountId),
            CancellationToken.None
        );

        result
            .Should()
            .Be(
                new PublicUserProfileDto(
                    user.UserAccountId,
                    user.Username,
                    user.FirstName,
                    user.LastName,
                    "Drinks lagers.",
                    $"https://storage.test/{avatarKey}?signed",
                    $"https://storage.test/{coverKey}?signed",
                    new ProfileLocationDto(
                        cityId,
                        "Portland",
                        "Oregon",
                        "US-OR",
                        "United States",
                        "US"
                    ),
                    user.CreatedAt,
                    7,
                    3
                )
            );
    }

    /// <summary>
    ///     <c>Photo.Hyperlink</c> holds an object key, so the DTO has to carry a signed URL rather
    ///     than the stored value: a bare key resolves against the calling page's own origin.
    /// </summary>
    [Fact]
    public async Task Handle_SignsTheAvatarKey_RatherThanReturningIt()
    {
        string avatarKey = $"avatars/{Guid.NewGuid()}/{Guid.NewGuid()}";
        UserAccount user = new()
        {
            UserAccountId = Guid.NewGuid(),
            Username = "test",
            FirstName = "Jane",
            LastName = "Doe",
            CreatedAt = new DateTime(2024, 1, 1),
            UserAvatar = new UserAvatar { Photo = new Photo { Hyperlink = avatarKey } },
        };
        _repoMock.Setup(r => r.GetByIdAsync(user.UserAccountId)).ReturnsAsync(user);

        PublicUserProfileDto result = await _handler.Handle(
            new GetPublicUserProfileByIdQuery(user.UserAccountId),
            CancellationToken.None
        );

        result.AvatarUrl.Should().NotBe(avatarKey);
        Uri.TryCreate(result.AvatarUrl, UriKind.Absolute, out Uri? uri).Should().BeTrue();
        uri!.Scheme.Should().BeOneOf("http", "https");
        uri.AbsolutePath.Should().EndWith(avatarKey);
        _storageMock.Verify(
            s => s.GetPresignedUrl(avatarKey, UserDtoMapper.PhotoUrlLifetime),
            Times.Once
        );
    }

    /// <summary>
    ///    The cover photo is signed on the same terms as the avatar, and separately from it.
    /// </summary>
    [Fact]
    public async Task Handle_SignsTheCoverPhotoKey_RatherThanReturningIt()
    {
        string coverKey = $"covers/{Guid.NewGuid()}/{Guid.NewGuid()}";
        UserAccount user = new()
        {
            UserAccountId = Guid.NewGuid(),
            Username = "test",
            FirstName = "Jane",
            LastName = "Doe",
            CreatedAt = new DateTime(2024, 1, 1),
            UserCoverPhoto = new UserCoverPhoto { Photo = new Photo { Hyperlink = coverKey } },
        };
        _repoMock.Setup(r => r.GetByIdAsync(user.UserAccountId)).ReturnsAsync(user);

        PublicUserProfileDto result = await _handler.Handle(
            new GetPublicUserProfileByIdQuery(user.UserAccountId),
            CancellationToken.None
        );

        result.CoverPhotoUrl.Should().NotBe(coverKey);
        Uri.TryCreate(result.CoverPhotoUrl, UriKind.Absolute, out Uri? uri).Should().BeTrue();
        uri!.Scheme.Should().BeOneOf("http", "https");
        uri.AbsolutePath.Should().EndWith(coverKey);
        result.AvatarUrl.Should().BeEmpty();
        _storageMock.Verify(
            s => s.GetPresignedUrl(coverKey, UserDtoMapper.PhotoUrlLifetime),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_ReturnsTheProfilesCity_AsItsLocation()
    {
        Guid cityId = Guid.NewGuid();
        UserAccount user = new()
        {
            UserAccountId = Guid.NewGuid(),
            Username = "test",
            FirstName = "Jane",
            LastName = "Doe",
            CreatedAt = new DateTime(2024, 1, 1),
            UserProfile = new UserProfile { CityId = cityId, City = Portland(cityId) },
        };
        _repoMock.Setup(r => r.GetByIdAsync(user.UserAccountId)).ReturnsAsync(user);

        PublicUserProfileDto result = await _handler.Handle(
            new GetPublicUserProfileByIdQuery(user.UserAccountId),
            CancellationToken.None
        );

        result
            .Location.Should()
            .Be(
                new ProfileLocationDto(cityId, "Portland", "Oregon", "US-OR", "United States", "US")
            );
    }

    [Fact]
    public async Task Handle_ReturnsEmptyBiographyAndAvatarUrl_WhenProfileMissing()
    {
        UserAccount user = new()
        {
            UserAccountId = Guid.NewGuid(),
            Username = "test",
            FirstName = "Jane",
            LastName = "Doe",
            CreatedAt = new DateTime(2024, 1, 1),
        };
        _repoMock.Setup(r => r.GetByIdAsync(user.UserAccountId)).ReturnsAsync(user);

        PublicUserProfileDto result = await _handler.Handle(
            new GetPublicUserProfileByIdQuery(user.UserAccountId),
            CancellationToken.None
        );

        result.Biography.Should().BeEmpty();
        result.AvatarUrl.Should().BeEmpty();
    }

    /// <summary>
    ///     Scenario 3 of issue #294: a profile with neither field set still returns, with the
    ///     location omitted and the cover-photo URL empty, so the client falls back to its own
    ///     defaults.
    /// </summary>
    [Fact]
    public async Task Handle_OmitsLocationAndCoverPhotoUrl_WhenNeitherIsSet()
    {
        UserAccount user = new()
        {
            UserAccountId = Guid.NewGuid(),
            Username = "test",
            FirstName = "Jane",
            LastName = "Doe",
            CreatedAt = new DateTime(2024, 1, 1),
            UserProfile = new UserProfile { Biography = "Drinks lagers." },
        };
        _repoMock.Setup(r => r.GetByIdAsync(user.UserAccountId)).ReturnsAsync(user);

        PublicUserProfileDto result = await _handler.Handle(
            new GetPublicUserProfileByIdQuery(user.UserAccountId),
            CancellationToken.None
        );

        result.Biography.Should().Be("Drinks lagers.");
        result.Location.Should().BeNull();
        result.CoverPhotoUrl.Should().BeEmpty();
        _storageMock.Verify(
            s => s.GetPresignedUrl(It.IsAny<string>(), It.IsAny<TimeSpan>()),
            Times.Never
        );
    }

    [Fact]
    public async Task Handle_ReturnsNoLocation_WhenAccountHasNoProfile()
    {
        UserAccount user = new()
        {
            UserAccountId = Guid.NewGuid(),
            Username = "test",
            FirstName = "Jane",
            LastName = "Doe",
            CreatedAt = new DateTime(2024, 1, 1),
        };
        _repoMock.Setup(r => r.GetByIdAsync(user.UserAccountId)).ReturnsAsync(user);

        PublicUserProfileDto result = await _handler.Handle(
            new GetPublicUserProfileByIdQuery(user.UserAccountId),
            CancellationToken.None
        );

        result.Location.Should().BeNull();
    }

    [Fact]
    public async Task Handle_ReturnsEmptyAvatarUrl_WhenProfileHasNoAvatar()
    {
        UserAccount user = new()
        {
            UserAccountId = Guid.NewGuid(),
            Username = "test",
            FirstName = "Jane",
            LastName = "Doe",
            CreatedAt = new DateTime(2024, 1, 1),
            UserProfile = new UserProfile { Biography = "Drinks lagers." },
        };
        _repoMock.Setup(r => r.GetByIdAsync(user.UserAccountId)).ReturnsAsync(user);

        PublicUserProfileDto result = await _handler.Handle(
            new GetPublicUserProfileByIdQuery(user.UserAccountId),
            CancellationToken.None
        );

        result.Biography.Should().Be("Drinks lagers.");
        result.AvatarUrl.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ReturnsEmptyAvatarUrl_WhenAvatarHasNoPhoto()
    {
        UserAccount user = new()
        {
            UserAccountId = Guid.NewGuid(),
            Username = "test",
            FirstName = "Jane",
            LastName = "Doe",
            CreatedAt = new DateTime(2024, 1, 1),
            UserProfile = new UserProfile { Biography = "Drinks lagers." },
            UserAvatar = new UserAvatar(),
        };
        _repoMock.Setup(r => r.GetByIdAsync(user.UserAccountId)).ReturnsAsync(user);

        PublicUserProfileDto result = await _handler.Handle(
            new GetPublicUserProfileByIdQuery(user.UserAccountId),
            CancellationToken.None
        );

        result.AvatarUrl.Should().BeEmpty();
        _storageMock.Verify(
            s => s.GetPresignedUrl(It.IsAny<string>(), It.IsAny<TimeSpan>()),
            Times.Never
        );
    }

    [Fact]
    public async Task Handle_ReturnsEmptyCoverPhotoUrl_WhenCoverPhotoHasNoPhoto()
    {
        UserAccount user = new()
        {
            UserAccountId = Guid.NewGuid(),
            Username = "test",
            FirstName = "Jane",
            LastName = "Doe",
            CreatedAt = new DateTime(2024, 1, 1),
            UserProfile = new UserProfile { Biography = "Drinks lagers." },
            UserCoverPhoto = new UserCoverPhoto(),
        };
        _repoMock.Setup(r => r.GetByIdAsync(user.UserAccountId)).ReturnsAsync(user);

        PublicUserProfileDto result = await _handler.Handle(
            new GetPublicUserProfileByIdQuery(user.UserAccountId),
            CancellationToken.None
        );

        result.CoverPhotoUrl.Should().BeEmpty();
        _storageMock.Verify(
            s => s.GetPresignedUrl(It.IsAny<string>(), It.IsAny<TimeSpan>()),
            Times.Never
        );
    }

    /// <summary>
    ///     <c>UserListRepository</c> reads the city's state/province and country through the same
    ///     joins, so a city with neither reads as a city name alone rather than failing the
    ///     mapping.
    /// </summary>
    [Fact]
    public async Task Handle_ReturnsTheCityName_WhenItsStateProvinceIsAbsent()
    {
        Guid cityId = Guid.NewGuid();
        UserAccount user = new()
        {
            UserAccountId = Guid.NewGuid(),
            Username = "test",
            FirstName = "Jane",
            LastName = "Doe",
            CreatedAt = new DateTime(2024, 1, 1),
            UserProfile = new UserProfile
            {
                CityId = cityId,
                City = new City { CityId = cityId, CityName = "Portland" },
            },
        };
        _repoMock.Setup(r => r.GetByIdAsync(user.UserAccountId)).ReturnsAsync(user);

        PublicUserProfileDto result = await _handler.Handle(
            new GetPublicUserProfileByIdQuery(user.UserAccountId),
            CancellationToken.None
        );

        result
            .Location.Should()
            .Be(
                new ProfileLocationDto(
                    cityId,
                    "Portland",
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    string.Empty
                )
            );
    }

    [Fact]
    public async Task Handle_Throws_WhenNotFound()
    {
        Guid id = Guid.NewGuid();
        _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((UserAccount?)null);

        Func<Task<PublicUserProfileDto>> act = async () =>
            await _handler.Handle(new GetPublicUserProfileByIdQuery(id), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
