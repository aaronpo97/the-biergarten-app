using AwesomeAssertions;
using Biergarten.Api.Features.Locations.Queries.GetStateProvince;
using Biergarten.Api.Features.Locations.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Locations.Queries;

public class GetStateProvinceHandlerTests
{
    private readonly GetStateProvinceHandler _handler;
    private readonly Mock<ILocationRepository> _repoMock = new();

    public GetStateProvinceHandlerTests()
    {
        _handler = new GetStateProvinceHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_ReturnsId_WhenStateProvinceExists()
    {
        int stateProvinceId = 100;
        _repoMock.Setup(r => r.GetStateProvinceIdAsync("ON")).ReturnsAsync(stateProvinceId);

        int? result = await _handler.Handle(
            new GetStateProvinceQuery("ON"),
            CancellationToken.None
        );

        result.Should().Be(stateProvinceId);
    }

    [Fact]
    public async Task Handle_ReturnsNull_WhenStateProvinceDoesNotExist()
    {
        _repoMock.Setup(r => r.GetStateProvinceIdAsync("ZZ")).ReturnsAsync((int?)null);

        int? result = await _handler.Handle(
            new GetStateProvinceQuery("ZZ"),
            CancellationToken.None
        );

        result.Should().BeNull();
    }
}
