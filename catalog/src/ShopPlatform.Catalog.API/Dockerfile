FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/ShopPlatform.Catalog.API/ShopPlatform.Catalog.API.csproj", "src/ShopPlatform.Catalog.API/"]
COPY ["src/ShopPlatform.Catalog.Application/ShopPlatform.Catalog.Application.csproj", "src/ShopPlatform.Catalog.Application/"]
COPY ["src/ShopPlatform.Catalog.Domain/ShopPlatform.Catalog.Domain.csproj", "src/ShopPlatform.Catalog.Domain/"]
COPY ["src/ShopPlatform.Catalog.Infrastructure/ShopPlatform.Catalog.Infrastructure.csproj", "src/ShopPlatform.Catalog.Infrastructure/"]
RUN dotnet restore "src/ShopPlatform.Catalog.API/ShopPlatform.Catalog.API.csproj"
COPY . .
WORKDIR "/src/src/ShopPlatform.Catalog.API"
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ShopPlatform.Catalog.API.dll"]