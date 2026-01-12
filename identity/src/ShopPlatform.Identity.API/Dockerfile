FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/ShopPlatform.Identity.API/ShopPlatform.Identity.API.csproj", "src/ShopPlatform.Identity.API/"]
COPY ["src/ShopPlatform.Identity.Application/ShopPlatform.Identity.Application.csproj", "src/ShopPlatform.Identity.Application/"]
COPY ["src/ShopPlatform.Identity.Domain/ShopPlatform.Identity.Domain.csproj", "src/ShopPlatform.Identity.Domain/"]
COPY ["src/ShopPlatform.Identity.Infrastructure/ShopPlatform.Identity.Infrastructure.csproj", "src/ShopPlatform.Identity.Infrastructure/"]
RUN dotnet restore "src/ShopPlatform.Identity.API/ShopPlatform.Identity.API.csproj"
COPY . .
WORKDIR "/src/src/ShopPlatform.Identity.API"
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ShopPlatform.Identity.API.dll"]