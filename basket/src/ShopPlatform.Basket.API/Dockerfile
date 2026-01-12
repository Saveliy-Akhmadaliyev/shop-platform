FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/ShopPlatform.Basket.API/ShopPlatform.Basket.API.csproj", "src/ShopPlatform.Basket.API/"]
COPY ["src/ShopPlatform.Basket.Application/ShopPlatform.Basket.Application.csproj", "src/ShopPlatform.Basket.Application/"]
COPY ["src/ShopPlatform.Basket.Domain/ShopPlatform.Basket.Domain.csproj", "src/ShopPlatform.Basket.Domain/"]
COPY ["src/ShopPlatform.Basket.Infrastructure/ShopPlatform.Basket.Infrastructure.csproj", "src/ShopPlatform.Basket.Infrastructure/"]
RUN dotnet restore "src/ShopPlatform.Basket.API/ShopPlatform.Basket.API.csproj"
COPY . .
WORKDIR "/src/src/ShopPlatform.Basket.API"
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ShopPlatform.Basket.API.dll"]