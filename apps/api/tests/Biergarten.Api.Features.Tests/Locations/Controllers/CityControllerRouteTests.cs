using System.Reflection;
using AwesomeAssertions;
using Biergarten.Api.Features.Locations.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Biergarten.Api.Features.Tests.Locations.Controllers;

public class CityControllerRouteTests
{
    [Fact]
    public void GetById_route_constraint_matches_the_parameter_type()
    {
        MethodInfo method = typeof(CityController).GetMethod(nameof(CityController.GetById))!;

        method.GetCustomAttribute<HttpGetAttribute>()!.Template.Should().Be("{id:guid}");
        method.GetParameters()[0].ParameterType.Should().Be<Guid>();
    }
}
