FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/ShopPlatform.File.API/ShopPlatform.File.API.csproj", "src/ShopPlatform.File.API/"]
COPY ["src/ShopPlatform.File.Application/ShopPlatform.File.Application.csproj", "src/ShopPlatform.File.Application/"]
COPY ["src/ShopPlatform.File.Domain/ShopPlatform.File.Domain.csproj", "src/ShopPlatform.File.Domain/"]
COPY ["src/ShopPlatform.File.Infrastructure/ShopPlatform.File.Infrastructure.csproj", "src/ShopPlatform.File.Infrastructure/"]
RUN dotnet restore "src/ShopPlatform.File.API/ShopPlatform.File.API.csproj"
COPY . .
WORKDIR "/src/src/ShopPlatform.File.API"
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ShopPlatform.File.API.dll"]