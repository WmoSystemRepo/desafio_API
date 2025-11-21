FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/CreditosConstituidos.Worker/CreditosConstituidos.Worker.csproj", "src/CreditosConstituidos.Worker/"]
COPY ["src/CreditosConstituidos.Application/CreditosConstituidos.Application.csproj", "src/CreditosConstituidos.Application/"]
COPY ["src/CreditosConstituidos.Infrastructure/CreditosConstituidos.Infrastructure.csproj", "src/CreditosConstituidos.Infrastructure/"]
COPY ["src/CreditosConstituidos.Domain/CreditosConstituidos.Domain.csproj", "src/CreditosConstituidos.Domain/"]
RUN dotnet restore "src/CreditosConstituidos.Worker/CreditosConstituidos.Worker.csproj"
COPY . .
WORKDIR "/src/src/CreditosConstituidos.Worker"
RUN dotnet build "CreditosConstituidos.Worker.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CreditosConstituidos.Worker.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CreditosConstituidos.Worker.dll"]


