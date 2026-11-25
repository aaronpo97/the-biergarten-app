FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
# Copy everything from the context (src/Core), matching the other Database.* Dockerfiles'
# context so ProjectReference paths resolve.
COPY . .
RUN dotnet build "./apps/database/Biergarten.Database.ApplicationStaging/Biergarten.Database.ApplicationStaging.sqlproj" -c $BUILD_CONFIGURATION -o /app/build
RUN dotnet tool install --tool-path /app/tools microsoft.sqlpackage

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final
WORKDIR /app
COPY --from=build /app/build/Biergarten.Database.ApplicationStaging.dacpac .
COPY --from=build /app/build/Biergarten.Database.Application.dacpac .
COPY --from=build /app/build/Biergarten.Database.Pipeline.dacpac .
COPY --from=build /app/tools/ ./tools/
COPY apps/database/Biergarten.Database.ApplicationStaging/publish.sh .
RUN chmod +x publish.sh
ENTRYPOINT ["./publish.sh"]
