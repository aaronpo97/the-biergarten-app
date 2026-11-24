FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
# Copy everything from the context (the repo root, filtered by .dockerignore), matching the other Database.* Dockerfiles so
# ProjectReference paths resolve.
COPY . .
RUN dotnet restore "./apps/pipeline/src/Database.Pipeline.Generation/Database.Pipeline.Generation.csproj"
RUN dotnet publish "./apps/pipeline/src/Database.Pipeline.Generation/Database.Pipeline.Generation.csproj" \
    -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
# SkiaSharp.NativeAssets.Linux ships libSkiaSharp.so, but that .so itself dynamically links
# libfontconfig, which the base image doesn't include.
RUN apt-get update && apt-get install -y --no-install-recommends libfontconfig1 \
    && rm -rf /var/lib/apt/lists/*
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "biergarten-pipeline.dll"]
