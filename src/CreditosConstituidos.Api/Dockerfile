FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/CreditosConstituidos.Api/CreditosConstituidos.Api.csproj", "src/CreditosConstituidos.Api/"]
COPY ["src/CreditosConstituidos.Application/CreditosConstituidos.Application.csproj", "src/CreditosConstituidos.Application/"]
COPY ["src/CreditosConstituidos.Infrastructure/CreditosConstituidos.Infrastructure.csproj", "src/CreditosConstituidos.Infrastructure/"]
COPY ["src/CreditosConstituidos.Domain/CreditosConstituidos.Domain.csproj", "src/CreditosConstituidos.Domain/"]
RUN dotnet restore "src/CreditosConstituidos.Api/CreditosConstituidos.Api.csproj"
COPY . .
WORKDIR "/src/src/CreditosConstituidos.Api"
RUN dotnet build "CreditosConstituidos.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CreditosConstituidos.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CreditosConstituidos.Api.dll"]


