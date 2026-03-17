FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

# Healthcheck do docker-compose não pode depender de ferramentas "por acaso".
# Instala curl para permitir check HTTP determinístico.
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl ca-certificates \
    && rm -rf /var/lib/apt/lists/*

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copia a solução e todos os projetos (estrutura atual: BuildingBlocks, Clientes.*, Cestas.*, etc.)
COPY . .

# Restaura e publica o projeto host (ele referencia todos os módulos)
RUN dotnet restore "HomeBrokerItau/HomeBrokerItau.csproj" \
    && dotnet publish "HomeBrokerItau/HomeBrokerItau.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "HomeBrokerItau.dll"]
