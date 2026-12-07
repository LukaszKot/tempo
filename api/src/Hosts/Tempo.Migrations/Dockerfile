# Build context: api/.
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /repo

COPY global.json Directory.Build.props Directory.Packages.props ./
COPY src/ src/
RUN dotnet publish src/Hosts/Tempo.Migrations/Tempo.Migrations.csproj -c Release -o /app

# Chiseled: no shell, non-root by default. -extra adds ICU, which SqlClient
# needs: it refuses globalization invariant mode.
FROM mcr.microsoft.com/dotnet/runtime:11.0-resolute-chiseled-extra
WORKDIR /app
COPY --from=build /app .

ENTRYPOINT ["dotnet", "Tempo.Migrations.dll"]
