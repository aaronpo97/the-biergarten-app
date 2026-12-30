using AwesomeAssertions;
using Biergarten.Api.Features.Breweries.Dtos;
using Biergarten.Api.Features.Breweries.Queries.GetAllBreweryTypes;
using Biergarten.Api.Features.Breweries.Repository;
using Moq;

namespace Biergarten.Api.Features.Tests.Breweries.Queries;

public class GetAllBreweryTypesHandlerTests
{
    private readonly Mock<IBreweryTypeRepository> _repository = new();

    [Fact]
    public async Task Handle_ReturnsTheRepositoryTypes()
    {
        BreweryTypeDto[] types = [new(1000, "Microbrewery")];
        _repository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(types);

        IEnumerable<BreweryTypeDto> result = await new GetAllBreweryTypesHandler(
            _repository.Object
        ).Handle(new GetAllBreweryTypesQuery(), TestContext.Current.CancellationToken);

        result.Should().Equal(types);
    }

    [Fact]
    public async Task Handle_WhenTheReadFails_Throws()
    {
        _repository
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("read failed"));

        Func<Task> act = () =>
            new GetAllBreweryTypesHandler(_repository.Object).Handle(
                new GetAllBreweryTypesQuery(),
                TestContext.Current.CancellationToken
            );

        await act.Should().ThrowAsync<InvalidOperationException>();
    }
}
