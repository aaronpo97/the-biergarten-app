FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY . .
RUN dotnet restore "Biergarten.slnx"
RUN dotnet build "Biergarten.slnx" -c $BUILD_CONFIGURATION

# Runs every Features.*.Tests and Shared.*.Tests project (unit + DbMocker-backed repository
# tests). API.Specs is excluded here since it's a separate BDD/integration suite, run by its own
# compose service against the live, seeded database.
FROM build AS final
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
RUN mkdir -p /app/test-results
ENTRYPOINT ["sh", "-c", "set -e; for proj in apps/api/tests/*.Tests libs/tests/*.Tests; do name=\"$(basename \"$proj\")\"; dotnet test --project \"$proj\" -c ${BUILD_CONFIGURATION:-Release} --results-directory /app/test-results -- --report-trx --report-trx-filename \"$name.trx\" --coverage --coverage-output-format cobertura --coverage-output \"$name.cobertura.xml\"; done"]
