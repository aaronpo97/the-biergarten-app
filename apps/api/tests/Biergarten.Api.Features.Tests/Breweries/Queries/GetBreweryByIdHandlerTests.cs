using System.Text.Json;
using AwesomeAssertions;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.Breweries.Dtos;
using Biergarten.Api.Features.Breweries.Queries.GetBreweryById;
using Biergarten.Api.Features.Breweries.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Breweries.Queries;

public class GetBreweryByIdHandlerTests
{
    private readonly GetBreweryByIdHandler _handler;
    private readonly Mock<IBreweryRepository> _repoMock = new();

    public GetBreweryByIdHandlerTests()
    {
        _handler = new GetBreweryByIdHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_ReturnsBrewery_WhenFound()
    {
        BreweryPost brewery = new() { BreweryPostId = Guid.NewGuid(), BreweryName = "Test" };
        _repoMock
            .Setup(r => r.GetByIdAsync(brewery.BreweryPostId, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(brewery);

        BreweryDto? result = await _handler.Handle(
            new GetBreweryByIdQuery(brewery.BreweryPostId),
            CancellationToken.None
        );

        result.Should().NotBeNull();
        result.BreweryPostId.Should().Be(brewery.BreweryPostId);
    }

    [Fact]
    public async Task Handle_MapsCoordinates_WithTheWireFormatTheClientsRead()
    {
        BreweryPost brewery = new()
        {
            BreweryPostId = Guid.NewGuid(),
            Location = new() { Coordinates = new CoordinateData(43.5, -79.25) },
        };
        _repoMock
            .Setup(r => r.GetByIdAsync(brewery.BreweryPostId, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(brewery);

        BreweryDto? result = await _handler.Handle(
            new GetBreweryByIdQuery(brewery.BreweryPostId),
            CancellationToken.None
        );

        JsonSerializer
            .Serialize(result!.Location!.Coordinates, JsonSerializerOptions.Web)
            .Should()
            .Be("""{"latitude":43.5,"longitude":-79.25}""");
    }

    [Theory]
    [InlineData((short)1998, 2000, "Brewpub", "https://brewery.example.com")]
    [InlineData(null, null, null, null)]
    public async Task Handle_MapsFoundingYearTypeAndWebsite(
        short? foundedYear,
        int? breweryTypeId,
        string? breweryType,
        string? website
    )
    {
        BreweryPost brewery = new()
        {
            BreweryPostId = Guid.NewGuid(),
            FoundedYear = foundedYear,
            BreweryTypeId = breweryTypeId,
            BreweryType = breweryType,
            Website = website,
        };
        _repoMock
            .Setup(r => r.GetByIdAsync(brewery.BreweryPostId, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(brewery);

        BreweryDto? result = await _handler.Handle(
            new GetBreweryByIdQuery(brewery.BreweryPostId),
            CancellationToken.None
        );

        result!.FoundedYear.Should().Be(foundedYear);
        result.BreweryTypeId.Should().Be(breweryTypeId);
        result.BreweryType.Should().Be(breweryType);
        result.Website.Should().Be(website);
    }

    [Fact]
    public async Task Handle_ReturnsNull_WhenNotFound()
    {
        Guid id = Guid.NewGuid();
        _repoMock
            .Setup(r => r.GetByIdAsync(id, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync((BreweryPost?)null);

        BreweryDto? result = await _handler.Handle(
            new GetBreweryByIdQuery(id),
            CancellationToken.None
        );

        result.Should().BeNull();
    }

    [Fact]
    public async Task Handle_WithRequestingUserId_IncludesYourRating()
    {
        Guid requestingUserId = Guid.NewGuid();
        BreweryPost brewery = new()
        {
            BreweryPostId = Guid.NewGuid(),
            BreweryName = "Test",
            YourRating = 4,
        };
        _repoMock
            .Setup(r =>
                r.GetByIdAsync(
                    brewery.BreweryPostId,
                    requestingUserId,
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(brewery);

        BreweryDto? result = await _handler.Handle(
            new GetBreweryByIdQuery(brewery.BreweryPostId, requestingUserId),
            CancellationToken.None
        );

        result.Should().NotBeNull();
        result!.YourRating.Should().Be(4);
    }

    [Fact]
    public async Task Handle_WithoutRequestingUserId_LeavesYourRatingNull()
    {
        BreweryPost brewery = new() { BreweryPostId = Guid.NewGuid(), BreweryName = "Test" };
        _repoMock
            .Setup(r => r.GetByIdAsync(brewery.BreweryPostId, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(brewery);

        BreweryDto? result = await _handler.Handle(
            new GetBreweryByIdQuery(brewery.BreweryPostId),
            CancellationToken.None
        );

        result.Should().NotBeNull();
        result!.YourRating.Should().BeNull();
    }
}
