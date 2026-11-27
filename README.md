# DevOps Portfolio

A progressive DevOps learning project.

## Technologies
- C#
- .NET
- Git

## Configuration

The application uses the APP_ENV
environment variable.

Default environment: development

## Run

dotnet run --project ./DevOpsPortfolio.App

## Build

dotnet build ./DevOpsPortfolio.App -c Release

## Docker

The application can be containerized using Docker.

### Build

```bash
docker build -t devops-portfolio:local .
```

### Run

```bash
docker run --rm devops-portfolio:local
```

### Environment configuration

```bash
docker run --rm -e APP_ENV=staging devops-portfolio:local
```

### Architecture

The Dockerfile uses a multi-stage build:

- Build stage: .NET SDK 10
- Runtime stage: .NET Runtime 10

The final image contains the published application
and the runtime required to execute it.

## Docker Compose Infrastructure

The project includes a local infrastructure based on Docker Compose.

### Services

- PostgreSQL 17
- Adminer 6

### Features

- Custom Docker bridge network
- Named volume for database persistence
- Environment-based configuration
- PostgreSQL healthcheck
- Service startup dependency

### Start infrastructure

Copy `.env.example` to `.env` and configure a local password.

```powershell
docker compose up -d
