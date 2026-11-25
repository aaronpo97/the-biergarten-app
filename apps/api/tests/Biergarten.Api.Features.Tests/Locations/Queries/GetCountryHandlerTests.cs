using AwesomeAssertions;
using Biergarten.Api.Features.Locations.Queries.GetCountry;
using Biergarten.Api.Features.Locations.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Locations.Queries;

public class GetCountryHandlerTests
{
    private readonly GetCountryHandler _handler;
    private readonly Mock<ILocationRepository> _repoMock = new();

    public GetCountryHandlerTests()
    {
        _handler = new GetCountryHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_ReturnsId_WhenCountryExists()
    {
        Guid countryId = Guid.NewGuid();
        _repoMock.Setup(r => r.GetCountryIdAsync("CA")).ReturnsAsync(countryId);

        Guid? result = await _handler.Handle(new GetCountryQuery("CA"), CancellationToken.None);

        result.Should().Be(countryId);
    }

    [Fact]
    public async Task Handle_ReturnsNull_WhenCountryDoesNotExist()
    {
        _repoMock.Setup(r => r.GetCountryIdAsync("ZZ")).ReturnsAsync((Guid?)null);

        Guid? result = await _handler.Handle(new GetCountryQuery("ZZ"), CancellationToken.None);

        result.Should().BeNull();
    }
}
