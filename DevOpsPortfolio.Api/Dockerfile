
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY ["DevOpsPortfolio.Api.csproj", "./"]

RUN dotnet restore "DevOpsPortfolio.Api.csproj"

COPY . .

RUN dotnet publish "DevOpsPortfolio.Api.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "DevOpsPortfolio.Api.dll"]
