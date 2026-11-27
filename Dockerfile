
# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy project file and restore dependencies
COPY ["DevOpsPortfolio.App/DevOpsPortfolio.App.csproj", "DevOpsPortfolio.App/"]

RUN dotnet restore "DevOpsPortfolio.App/DevOpsPortfolio.App.csproj"

# Copy source code
COPY . .

WORKDIR /src/DevOpsPortfolio.App

# Publish application
RUN dotnet publish "DevOpsPortfolio.App.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false


# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final

WORKDIR /app

ENV APP_ENV=production

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "DevOpsPortfolio.App.dll"]
