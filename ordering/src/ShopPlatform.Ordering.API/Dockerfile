FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/ShopPlatform.Ordering.API/ShopPlatform.Ordering.API.csproj", "src/ShopPlatform.Ordering.API/"]
COPY ["src/ShopPlatform.Ordering.Application/ShopPlatform.Ordering.Application.csproj", "src/ShopPlatform.Ordering.Application/"]
COPY ["src/ShopPlatform.Ordering.Domain/ShopPlatform.Ordering.Domain.csproj", "src/ShopPlatform.Ordering.Domain/"]
COPY ["src/ShopPlatform.Ordering.Infrastructure/ShopPlatform.Ordering.Infrastructure.csproj", "src/ShopPlatform.Ordering.Infrastructure/"]
RUN dotnet restore "src/ShopPlatform.Ordering.API/ShopPlatform.Ordering.API.csproj"
COPY . .
WORKDIR "/src/src/ShopPlatform.Ordering.API"
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ShopPlatform.Ordering.API.dll"]