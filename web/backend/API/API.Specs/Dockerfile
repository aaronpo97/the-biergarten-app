FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# See API.Core/Dockerfile for why this copies every project file (with real relative paths) and
# restores against Biergarten.API.slnx rather than hand-listing API.Specs' transitive dependencies.
COPY ["Biergarten.API.slnx", "./"]
# Central package management: every csproj below gets its versions from here.
COPY ["Directory.Packages.props", "./"]
COPY ["Directory.Build.props", "./"]
COPY ["API/API.Core/API.Core.csproj", "API/API.Core/"]
COPY ["API/API.Specs/API.Specs.csproj", "API/API.Specs/"]
COPY ["Database/Connection/Database.Connection/Database.Connection.csproj", "Database/Connection/Database.Connection/"]
COPY ["Database/Pipeline/Database.Pipeline.Generation/Database.Pipeline.Generation.csproj", "Database/Pipeline/Database.Pipeline.Generation/"]
COPY ["Database/Pipeline/Database.Pipeline.Generation.Tests/Database.Pipeline.Generation.Tests.csproj", "Database/Pipeline/Database.Pipeline.Generation.Tests/"]
COPY ["Database/Pipeline/Database.Pipeline.TransformLoad/Database.Pipeline.TransformLoad.csproj", "Database/Pipeline/Database.Pipeline.TransformLoad/"]
COPY ["Database/Schema/Database.Schema.Application/Database.Schema.Application.sqlproj", "Database/Schema/Database.Schema.Application/"]
COPY ["Database/Schema/Database.Schema.ApplicationStaging/Database.Schema.ApplicationStaging.sqlproj", "Database/Schema/Database.Schema.ApplicationStaging/"]
COPY ["Database/Schema/Database.Schema.Generation/Database.Schema.Generation.sqlproj", "Database/Schema/Database.Schema.Generation/"]
COPY ["Domain/Domain.Entities/Domain.Entities.csproj", "Domain/Domain.Entities/"]
COPY ["Domain/Domain.Exceptions/Domain.Exceptions.csproj", "Domain/Domain.Exceptions/"]
COPY ["Features/Features.Breweries/Features.Breweries.csproj", "Features/Features.Breweries/"]
COPY ["Features/Features.Breweries.Tests/Features.Breweries.Tests.csproj", "Features/Features.Breweries.Tests/"]
COPY ["Features/Features.Emails/Features.Emails.csproj", "Features/Features.Emails/"]
COPY ["Features/Features.Emails.Templates/Features.Emails.Templates.csproj", "Features/Features.Emails.Templates/"]
COPY ["Features/Features.Emails.Tests/Features.Emails.Tests.csproj", "Features/Features.Emails.Tests/"]
COPY ["Features/Features.Locations/Features.Locations.csproj", "Features/Features.Locations/"]
COPY ["Features/Features.Locations.Tests/Features.Locations.Tests.csproj", "Features/Features.Locations.Tests/"]
COPY ["Features/Features.PhotoUpload/Features.PhotoUpload.csproj", "Features/Features.PhotoUpload/"]
COPY ["Features/Features.PhotoUpload.Tests/Features.PhotoUpload.Tests.csproj", "Features/Features.PhotoUpload.Tests/"]
COPY ["Features/Features.Users/Features.Users.csproj", "Features/Features.Users/"]
COPY ["Features/Features.Users.Tests/Features.Users.Tests.csproj", "Features/Features.Users.Tests/"]
COPY ["Configuration/Configuration.csproj", "Configuration/"]
COPY ["Shared/Shared.Application/Shared.Application.csproj", "Shared/Shared.Application/"]
COPY ["Shared/Shared.Application.Tests/Shared.Application.Tests.csproj", "Shared/Shared.Application.Tests/"]
COPY ["Shared/Shared.Contracts/Shared.Contracts.csproj", "Shared/Shared.Contracts/"]
COPY ["Shared/Shared.Security/Shared.Security.csproj", "Shared/Shared.Security/"]
RUN dotnet restore "Biergarten.API.slnx"
COPY . .
WORKDIR "/src/API/API.Specs"
RUN dotnet build "./API.Specs.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS final
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*
RUN mkdir -p /app/test-results/api-specs
WORKDIR /src/API/API.Specs
ENTRYPOINT ["dotnet", "test", "--project", "API.Specs.csproj", "-c", "Release", "--results-directory", "/app/test-results/api-specs", "--", "--report-trx", "--report-trx-filename", "results.trx", "--coverage", "--coverage-output-format", "cobertura", "--coverage-output", "coverage.cobertura.xml"]
