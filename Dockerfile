FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["SmartCommerce.API/SmartCommerce.API.csproj", "SmartCommerce.API/"]
COPY ["SmartCommerce.Application/SmartCommerce.Application.csproj", "SmartCommerce.Application/"]
COPY ["SmartCommerce.Domain/SmartCommerce.Domain.csproj", "SmartCommerce.Domain/"]
COPY ["SmartCommerce.Infrastructure/SmartCommerce.Infrastructure.csproj", "SmartCommerce.Infrastructure/"]
RUN dotnet restore "SmartCommerce.API/SmartCommerce.API.csproj"
COPY . .
WORKDIR "/src/SmartCommerce.API"
RUN dotnet build "SmartCommerce.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SmartCommerce.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SmartCommerce.API.dll"]
