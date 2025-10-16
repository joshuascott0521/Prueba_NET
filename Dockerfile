FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/TravelRequests.Api/TravelRequests.Api.csproj", "src/TravelRequests.Api/"]
COPY ["src/TravelRequests.Application/TravelRequests.Application.csproj", "src/TravelRequests.Application/"]
COPY ["src/TravelRequests.Domain/TravelRequests.Domain.csproj", "src/TravelRequests.Domain/"]
COPY ["src/TravelRequests.Infrastructure/TravelRequests.Infrastructure.csproj", "src/TravelRequests.Infrastructure/"]
RUN dotnet restore "src/TravelRequests.Api/TravelRequests.Api.csproj"
COPY . .
WORKDIR "/src/src/TravelRequests.Api"
RUN dotnet build "TravelRequests.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "TravelRequests.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TravelRequests.Api.dll"]
