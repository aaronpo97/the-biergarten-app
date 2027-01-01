using System.Reflection;
using AwesomeAssertions;
using Biergarten.Api.Domain.Entities;
using Biergarten.Api.Features.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Biergarten.Api.Features.Tests.Architecture;

/// <summary>Makes sure that no public contract contains a domain entity.</summary>
/// <remarks>
///     The contracts are controller signatures, MediatR requests and results, notifications, DTOs
///     and all the types in them.
/// </remarks>
public class ContractBoundaryTests
{
    private static readonly string EntityNamespace = typeof(BreweryPost).Namespace!;

    private static readonly Assembly FeaturesAssembly = typeof(ResponseBody).Assembly;

    [Fact]
    public void PublicContracts_NameNoDomainEntity()
    {
        (string Path, Type Type)[] roots = Roots().ToArray();
        roots.Should().NotBeEmpty("an empty root set would pass without checking anything");

        List<string> leaks = [];

        foreach ((string path, Type type) in roots)
            Walk(path, type, [], leaks);

        leaks.Should().BeEmpty("public contracts use DTOs, never domain entities");
    }

    private static IEnumerable<(string, Type)> Roots()
    {
        foreach (Type type in FeaturesAssembly.GetTypes())
        {
            if (type.IsAssignableTo(typeof(ControllerBase)))
            {
                foreach (
                    MethodInfo action in type.GetMethods(
                        BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly
                    )
                )
                {
                    string name = $"{type.Name}.{action.Name}";
                    yield return ($"{name} return", action.ReturnType);
                    foreach (ParameterInfo parameter in action.GetParameters())
                        yield return ($"{name}({parameter.Name})", parameter.ParameterType);
                }
            }

            Type[] interfaces = type.GetInterfaces();

            foreach (
                Type request in interfaces.Where(i =>
                    i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequest<>)
                )
            )
            {
                yield return (type.Name, type);
                yield return ($"{type.Name} result", request.GetGenericArguments()[0]);
            }

            if (interfaces.Contains(typeof(IRequest)) || interfaces.Contains(typeof(INotification)))
                yield return (type.Name, type);

            // A static class is a mapper, which can use entities and DTOs together.
            bool isStatic = type is { IsAbstract: true, IsSealed: true };
            if (!isStatic && type.Namespace?.EndsWith(".Dtos", StringComparison.Ordinal) == true)
                yield return (type.Name, type);
        }
    }

    private static void Walk(string path, Type type, HashSet<Type> visited, List<string> leaks)
    {
        if (type.Namespace == EntityNamespace)
        {
            leaks.Add($"{path}: {type.Name}");
            return;
        }

        if (type.HasElementType)
        {
            Walk(path, type.GetElementType()!, visited, leaks);
            return;
        }

        foreach (Type argument in type.IsGenericType ? type.GetGenericArguments() : [])
            Walk(path, argument, visited, leaks);

        if (type.Assembly != FeaturesAssembly || !visited.Add(type))
            return;

        foreach (
            PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
        )
            Walk($"{path}.{property.Name}", property.PropertyType, visited, leaks);
    }
}
