# Build context: api/.
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /repo

COPY global.json Directory.Build.props Directory.Packages.props ./
COPY src/ src/
RUN dotnet publish src/Hosts/Tempo.Api/Tempo.Api.csproj -c Release -o /app

# Chiseled: no shell, non-root by default. "extra" keeps ICU and tzdata.
FROM mcr.microsoft.com/dotnet/aspnet:11.0-resolute-chiseled-extra
WORKDIR /app
COPY --from=build /app .

EXPOSE 8080
ENTRYPOINT ["dotnet", "Tempo.Api.dll"]
