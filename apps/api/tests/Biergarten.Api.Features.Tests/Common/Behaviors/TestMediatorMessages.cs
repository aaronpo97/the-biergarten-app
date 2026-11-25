using MediatR;

namespace Biergarten.Api.Features.Tests.Common.Behaviors;

// ReSharper disable NotAccessedPositionalProperty.Global
public sealed record TestRequest(string Username, string Password) : IRequest<TestResponse>;

public sealed record TestResponse(string Value);
// ReSharper restore NotAccessedPositionalProperty.Global
