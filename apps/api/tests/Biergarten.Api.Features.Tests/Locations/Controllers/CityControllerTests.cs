using AwesomeAssertions;
using Biergarten.Api.Features.Common;
using Biergarten.Api.Features.Locations.Controllers;
using Biergarten.Api.Features.Locations.Dtos;
using Biergarten.Api.Features.Locations.Queries.GetAllCities;
using Biergarten.Api.Features.Locations.Queries.GetCityById;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Biergarten.Api.Features.Tests.Locations.Controllers;

public class CityControllerTests
{
    private readonly CityController _controller;
    private readonly Mock<IMediator> _mediatorMock = new();

    public CityControllerTests()
    {
        _controller = new CityController(_mediatorMock.Object);
    }

    [Fact]
    public async Task GetById_ReturnsOkWithCity_WhenFound()
    {
        CityDto city = new(Guid.NewGuid(), "Toronto", "Ontario", "ON", "Canada", "CA", 3);
        _mediatorMock
            .Setup(m => m.Send(new GetCityByIdQuery(city.CityId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(city);

        ActionResult<ResponseBody<CityDto>> result = await _controller.GetById(
            city.CityId,
            CancellationToken.None
        );

        OkObjectResult ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ResponseBody<CityDto> body = ok.Value.Should().BeOfType<ResponseBody<CityDto>>().Subject;
        body.Message.Should().Be("City retrieved successfully.");
        body.Payload.Should().Be(city);
    }

    [Fact]
    public async Task GetById_ReturnsNotFoundWithMessage_WhenMissing()
    {
        Guid id = Guid.NewGuid();
        _mediatorMock
            .Setup(m => m.Send(new GetCityByIdQuery(id), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CityDto?)null);

        ActionResult<ResponseBody<CityDto>> result = await _controller.GetById(
            id,
            CancellationToken.None
        );

        NotFoundObjectResult notFound = result
            .Result.Should()
            .BeOfType<NotFoundObjectResult>()
            .Subject;
        ResponseBody body = notFound.Value.Should().BeOfType<ResponseBody>().Subject;
        body.Message.Should().Be($"City with ID {id} not found.");
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithCities()
    {
        List<CityDto> cities = [new(Guid.NewGuid(), "Toronto", "Ontario", "ON", "Canada", "CA", 3)];
        _mediatorMock
            .Setup(m => m.Send(new GetAllCitiesQuery(null, null), It.IsAny<CancellationToken>()))
            .ReturnsAsync(cities);

        ActionResult<ResponseBody<IEnumerable<CityDto>>> result = await _controller.GetAll(
            null,
            null,
            CancellationToken.None
        );

        OkObjectResult ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ResponseBody<IEnumerable<CityDto>> body = ok
            .Value.Should()
            .BeOfType<ResponseBody<IEnumerable<CityDto>>>()
            .Subject;
        body.Message.Should().Be("Cities retrieved successfully.");
        body.Payload.Should().Equal(cities);
    }

    [Fact]
    public async Task GetAll_ForwardsLimitAndOffsetToQuery()
    {
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetAllCitiesQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        await _controller.GetAll(5, 15, CancellationToken.None);

        _mediatorMock.Verify(
            m => m.Send(new GetAllCitiesQuery(5, 15), It.IsAny<CancellationToken>()),
            Times.Once
        );
    }
}
