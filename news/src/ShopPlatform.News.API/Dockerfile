FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/ShopPlatform.News.API/ShopPlatform.News.API.csproj", "src/ShopPlatform.News.API/"]
COPY ["src/ShopPlatform.News.Application/ShopPlatform.News.Application.csproj", "src/ShopPlatform.News.Application/"]
COPY ["src/ShopPlatform.News.Domain/ShopPlatform.News.Domain.csproj", "src/ShopPlatform.News.Domain/"]
COPY ["src/ShopPlatform.News.Infrastructure/ShopPlatform.News.Infrastructure.csproj", "src/ShopPlatform.News.Infrastructure/"]
RUN dotnet restore "src/ShopPlatform.News.API/ShopPlatform.News.API.csproj"
COPY . .
WORKDIR "/src/src/ShopPlatform.News.API"
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ShopPlatform.News.API.dll"]