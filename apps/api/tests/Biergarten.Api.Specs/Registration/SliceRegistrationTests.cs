using System.Reflection;
using AwesomeAssertions;
using Biergarten.Api;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.Extensions.DependencyInjection;

namespace Biergarten.Api.Specs.Registration;

/// <summary>Checks the slice registration of the API.</summary>
/// <remarks>
///     If a slice is absent from <see cref="ServiceCollectionExtensions.SliceAssemblies" />, its
///     validation does not run and no error occurs. If a controller assembly occurs two times, each
///     of its routes occurs two times.
/// </remarks>
public class SliceRegistrationTests
{
    private static readonly Type[] HandledInterfaces =
    [
        typeof(IValidator<>),
        typeof(IRequestHandler<>),
        typeof(IRequestHandler<,>),
        typeof(INotificationHandler<>),
    ];

    [Fact]
    public void AddValidationAndMediatR_RegistersEveryValidatorAndHandlerInEachSlice()
    {
        IServiceCollection services = new ServiceCollection();
        services.AddValidationAndMediatR();
        HashSet<Type> registered = services
            .Select(descriptor => descriptor.ImplementationType)
            .OfType<Type>()
            .ToHashSet();

        List<Type> expected = ApiAndSliceAssemblies()
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type =>
                type is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false }
            )
            .Where(ImplementsHandledInterface)
            .ToList();

        expected.Should().NotBeEmpty("the API and its slices define validators and handlers");
        expected
            .Where(type => !registered.Contains(type))
            .Select(type => type.FullName)
            .Should()
            .BeEmpty("every validator and handler in a referenced slice must be registered");
    }

    [Fact]
    public void AddApiControllers_AddsEachControllerAssemblyOnce()
    {
        IServiceCollection services = new ServiceCollection();
        services.AddApiControllers();
        ApplicationPartManager partManager = services
            .Select(descriptor => descriptor.ImplementationInstance)
            .OfType<ApplicationPartManager>()
            .Single();

        partManager
            .ApplicationParts.GroupBy(part => part.Name)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .Should()
            .BeEmpty("a controller assembly added twice maps its routes twice");
    }

    private static IEnumerable<Assembly> ApiAndSliceAssemblies()
    {
        Assembly api = typeof(Program).Assembly;
        return api.GetReferencedAssemblies()
            .Where(name =>
                name.Name?.StartsWith("Biergarten.Api.", StringComparison.Ordinal) == true
            )
            .Select(Assembly.Load)
            .Prepend(api);
    }

    private static bool ImplementsHandledInterface(Type type) =>
        type.GetInterfaces()
            .Any(contract =>
                contract.IsGenericType
                && HandledInterfaces.Contains(contract.GetGenericTypeDefinition())
            );
}
