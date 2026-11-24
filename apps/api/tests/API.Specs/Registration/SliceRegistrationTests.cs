using System.Reflection;
using API.Core;
using AwesomeAssertions;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace API.Specs.Registration;

/// <summary>
///     Checks that every validator and MediatR handler in the API and its feature slices is
///     registered, so a slice left out of <see cref="ServiceCollectionExtensions.SliceAssemblies" />
///     fails here instead of silently skipping validation at runtime.
/// </summary>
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

    private static IEnumerable<Assembly> ApiAndSliceAssemblies()
    {
        Assembly api = typeof(Program).Assembly;
        return api.GetReferencedAssemblies()
            .Where(name => name.Name?.StartsWith("Features.", StringComparison.Ordinal) == true)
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
