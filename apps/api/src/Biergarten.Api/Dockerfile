# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
ARG APP_UID=1000
# Owned by the app user so a named volume mounted here inherits writable ownership.
RUN mkdir -p /keys && chown $APP_UID /keys
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy the build props and every project file first, keeping their relative paths, because
# ProjectReference paths resolve relative to each csproj. The `dotnet restore` layer then stays
# cached until a project file or package version changes, independent of source-only edits.
# `COPY --parents` with `**` needs the docker/dockerfile:1 syntax line at the top of this file.
COPY --parents Directory.Build.props Directory.Packages.props global.json **/*.csproj ./
RUN dotnet restore "apps/api/src/Biergarten.Api/Biergarten.Api.csproj"
COPY . .
WORKDIR "/src/apps/api/src/Biergarten.Api"
RUN dotnet build "./Biergarten.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Biergarten.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Biergarten.Api.dll"]
