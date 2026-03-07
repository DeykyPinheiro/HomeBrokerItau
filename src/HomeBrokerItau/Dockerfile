FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["HomeBrokerItau/HomeBrokerItau.csproj", "HomeBrokerItau/"]
COPY ["HomeBrokerItau.Shared/HomeBrokerItau.Shared.csproj", "HomeBrokerItau.Shared/"]
COPY ["HomeBrokerItau.Modules.Clientes/HomeBrokerItau.Modules.Clientes.csproj", "HomeBrokerItau.Modules.Clientes/"]
COPY ["HomeBrokerItau.Modules.Cestas/HomeBrokerItau.Modules.Cestas.csproj", "HomeBrokerItau.Modules.Cestas/"]
COPY ["HomeBrokerItau.Modules.Compras/HomeBrokerItau.Modules.Compras.csproj", "HomeBrokerItau.Modules.Compras/"]
COPY ["HomeBrokerItau.Modules.Cotacoes/HomeBrokerItau.Modules.Cotacoes.csproj", "HomeBrokerItau.Modules.Cotacoes/"]
COPY ["HomeBrokerItau.Modules.Custodia/HomeBrokerItau.Modules.Custodia.csproj", "HomeBrokerItau.Modules.Custodia/"]
COPY ["HomeBrokerItau.Modules.Distribuicao/HomeBrokerItau.Modules.Distribuicao.csproj", "HomeBrokerItau.Modules.Distribuicao/"]
COPY ["HomeBrokerItau.Modules.IR/HomeBrokerItau.Modules.IR.csproj", "HomeBrokerItau.Modules.IR/"]
COPY ["HomeBrokerItau.Modules.Rebalanceamento/HomeBrokerItau.Modules.Rebalanceamento.csproj", "HomeBrokerItau.Modules.Rebalanceamento/"]

RUN dotnet restore "HomeBrokerItau/HomeBrokerItau.csproj"

COPY . .

RUN dotnet build "HomeBrokerItau/HomeBrokerItau.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "HomeBrokerItau/HomeBrokerItau.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HomeBrokerItau.dll"]
