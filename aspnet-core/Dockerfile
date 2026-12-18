# Build context: aspnet-core/
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore first so the package layer is cached when only code changes
COPY global.json VehicleExplorer.sln ./
COPY src/VehicleExplorer.Domain/*.csproj src/VehicleExplorer.Domain/
COPY src/VehicleExplorer.Application.Contracts/*.csproj src/VehicleExplorer.Application.Contracts/
COPY src/VehicleExplorer.Application/*.csproj src/VehicleExplorer.Application/
COPY src/VehicleExplorer.Infrastructure/*.csproj src/VehicleExplorer.Infrastructure/
COPY src/VehicleExplorer.Web.Host/*.csproj src/VehicleExplorer.Web.Host/
RUN dotnet restore src/VehicleExplorer.Web.Host/VehicleExplorer.Web.Host.csproj

COPY src/ src/
RUN dotnet publish src/VehicleExplorer.Web.Host/VehicleExplorer.Web.Host.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
COPY --from=build /app/publish .
# The aspnet image ships a non-root "app" user
USER $APP_UID
ENTRYPOINT ["dotnet", "VehicleExplorer.Web.Host.dll"]
