FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
# Copy everything from the context (web/backend), matching the other Database.* Dockerfiles so
# ProjectReference paths resolve.
COPY . .
RUN dotnet restore "./Database/Pipeline/Database.Pipeline.Generation/Database.Pipeline.Generation.csproj"
RUN dotnet publish "./Database/Pipeline/Database.Pipeline.Generation/Database.Pipeline.Generation.csproj" \
    -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "biergarten-pipeline.dll"]
