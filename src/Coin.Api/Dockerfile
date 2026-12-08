# Build from the repository root:  docker build -f src/Coin.Api/Dockerfile -t coin-api .

# ---- Stage 1: build with the full .NET SDK ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore first so this layer is cached when only code changes.
COPY src/Coin.Core/Coin.Core.csproj src/Coin.Core/
COPY src/Coin.Api/Coin.Api.csproj src/Coin.Api/
RUN dotnet restore src/Coin.Api/Coin.Api.csproj

COPY src/ src/
RUN dotnet publish src/Coin.Api/Coin.Api.csproj -c Release -o /app --no-restore

# ---- Stage 2: minimal, non-root runtime image ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled AS runtime
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Coin.Api.dll"]
