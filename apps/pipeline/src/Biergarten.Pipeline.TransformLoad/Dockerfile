FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
# Copy everything from the context, matching the other Database.* Dockerfiles so
# ProjectReference paths resolve. For prod, the publish-pipeline-transform-load CI job produces
# pipeline.bak in this directory just before building this image; dev/test/min build without it,
# and the program runs in load-only mode instead (see Program.cs).
COPY . .
RUN dotnet publish "./apps/pipeline/src/Biergarten.Pipeline.TransformLoad/Biergarten.Pipeline.TransformLoad.csproj" \
    -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
# BACKUP DATABASE writes .bak files with restrictive (660, no "other" access) permissions, which
# COPY preserves; this container runs as the sqlserver image's own mssql UID (10001) so it can
# write into the shared /var/opt/mssql volume, which isn't necessarily the owning UID of this
# baked-in file, so make it world-readable explicitly, when it exists at all.
RUN [ ! -f pipeline.bak ] || chmod 644 pipeline.bak
ENTRYPOINT ["dotnet", "Biergarten.Pipeline.TransformLoad.dll"]
