# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# See apps/api/src/Biergarten.Api/Dockerfile for why this copies only the props and project files before restore.
COPY --parents Directory.Build.props Directory.Packages.props global.json **/*.csproj ./
RUN dotnet restore "apps/api/tests/Biergarten.Api.Specs/Biergarten.Api.Specs.csproj"
COPY . .
WORKDIR "/src/apps/api/tests/Biergarten.Api.Specs"
RUN dotnet build "./Biergarten.Api.Specs.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS final
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*
RUN mkdir -p /app/test-results/api-specs
WORKDIR /src/apps/api/tests/Biergarten.Api.Specs
ENTRYPOINT ["dotnet", "test", "--project", "Biergarten.Api.Specs.csproj", "-c", "Release", "--results-directory", "/app/test-results/api-specs", "--", "--report-trx", "--report-trx-filename", "results.trx", "--coverage", "--coverage-output-format", "cobertura", "--coverage-output", "coverage.cobertura.xml"]
