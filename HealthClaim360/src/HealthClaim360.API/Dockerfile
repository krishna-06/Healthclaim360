FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/HealthClaim360.API/HealthClaim360.API.csproj", "src/HealthClaim360.API/"]
COPY ["src/HealthClaim360.Application/HealthClaim360.Application.csproj", "src/HealthClaim360.Application/"]
COPY ["src/HealthClaim360.Domain/HealthClaim360.Domain.csproj", "src/HealthClaim360.Domain/"]
COPY ["src/HealthClaim360.Infrastructure/HealthClaim360.Infrastructure.csproj", "src/HealthClaim360.Infrastructure/"]

RUN dotnet restore "src/HealthClaim360.API/HealthClaim360.API.csproj"

COPY . .
WORKDIR "/src/src/HealthClaim360.API"
RUN dotnet build "HealthClaim360.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "HealthClaim360.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HealthClaim360.API.dll"]
