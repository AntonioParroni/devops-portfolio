[![CI Status](https://github.com/AntonioParroni/devops-portfolio/actions/workflows/ci.yml/badge.svg)](https://github.com/AntonioParroni/devops-portfolio/actions)

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![Docker](https://img.shields.io/badge/Docker-Ready-2496ED?logo=docker)
![License](https://img.shields.io/badge/License-MIT-green)

# DevOps Portfolio

A progressive DevOps learning project.



https://antonioparroni.is-a.dev/

http://13.62.185.152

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
```

## ASP.NET Core API

The portfolio includes a containerized ASP.NET Core
Web API connected to PostgreSQL.

### Architecture

- ASP.NET Core 10
- PostgreSQL 17
- Npgsql
- Docker Compose
- Multi-stage Docker build

### Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | /health | Application health |
| GET | /tasks | Retrieve tasks |
| POST | /tasks | Create a task |

### Start the infrastructure

```bash
docker compose up -d --build
```

### Test the API

```bash
curl http://localhost:5000/health
curl http://localhost:5000/tasks
```

### Stop

```bash
docker compose down
```
