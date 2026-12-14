using AwesomeAssertions;
using Biergarten.Api.Features.Beers.Controllers;
using Biergarten.Api.Features.Beers.Dtos;
using Biergarten.Api.Features.Beers.Queries.GetAllBeers;
using Biergarten.Api.Features.Beers.Queries.GetBreweryBeers;
using Biergarten.Api.Features.Common;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Biergarten.Api.Features.Tests.Beers.Controllers;

public class BeerControllerTests
{
    private readonly BeerController _controller;
    private readonly Mock<IMediator> _mediatorMock = new();

    public BeerControllerTests()
    {
        _controller = new BeerController(_mediatorMock.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
        };
    }

    [Fact]
    public async Task GetAll_SendsThePagingAsTheQuery_AndReturnsOk()
    {
        _mediatorMock
            .Setup(m => m.Send(new GetAllBeersQuery(5, 10), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        ActionResult<ResponseBody<IEnumerable<BeerDto>>> result = await _controller.GetAll(
            5,
            10,
            CancellationToken.None
        );

        OkObjectResult ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should()
            .BeOfType<ResponseBody<IEnumerable<BeerDto>>>()
            .Which.Message.Should()
            .Be("Beers retrieved successfully.");
        _mediatorMock.Verify(
            m => m.Send(new GetAllBeersQuery(5, 10), It.IsAny<CancellationToken>()),
            Times.Once
        );
    }

    [Fact]
    public async Task GetByBrewery_SendsTheRouteIdAndPagingAsTheQuery_AndReturnsOk()
    {
        Guid breweryId = Guid.NewGuid();
        _mediatorMock
            .Setup(m =>
                m.Send(new GetBreweryBeersQuery(breweryId, 5, 10), It.IsAny<CancellationToken>())
            )
            .ReturnsAsync([]);

        ActionResult<ResponseBody<IEnumerable<BeerDto>>> result = await _controller.GetByBrewery(
            breweryId,
            5,
            10,
            CancellationToken.None
        );

        result.Result.Should().BeOfType<OkObjectResult>();
        _mediatorMock.Verify(
            m => m.Send(new GetBreweryBeersQuery(breweryId, 5, 10), It.IsAny<CancellationToken>()),
            Times.Once
        );
    }
}
