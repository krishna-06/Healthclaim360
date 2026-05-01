# HealthClaim360 — Cloud-Native Healthcare Claims Processing API

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![C#](https://img.shields.io/badge/C%23-12-239120?logo=csharp)
![Azure](https://img.shields.io/badge/Azure-Cloud-0078D4?logo=microsoftazure)
![Kafka](https://img.shields.io/badge/Apache-Kafka-231F20?logo=apachekafka)
![Angular](https://img.shields.io/badge/Angular-18-DD0031?logo=angular)
![Docker](https://img.shields.io/badge/Docker-Container-2496ED?logo=docker)
![CI/CD](https://img.shields.io/badge/CI%2FCD-GitHub_Actions-2088FF?logo=githubactions)
![License](https://img.shields.io/badge/License-MIT-green)

A **production-grade healthcare claims processing system** built with Clean Architecture, CQRS pattern, event-driven microservices, and cloud-native deployment — reflecting real-world patterns used in enterprise healthcare IT systems.

---

## Architecture Overview

```
┌─────────────────────────────────────────────────────────────┐
│                    Angular 18 Dashboard                      │
│              (Claims UI · RxJS · JWT Auth)                   │
└──────────────────────────┬──────────────────────────────────┘
                           │ HTTP / REST
┌──────────────────────────▼──────────────────────────────────┐
│              ASP.NET Core Web API (.NET 8)                   │
│         (Controllers · JWT · Swagger · CORS)                 │
└──────────────────────────┬──────────────────────────────────┘
                           │ MediatR / CQRS
┌──────────────────────────▼──────────────────────────────────┐
│                   Application Layer                          │
│           (Commands · Queries · Handlers · DTOs)             │
└──────────────────────────┬──────────────────────────────────┘
                           │
        ┌──────────────────┼──────────────────┐
        │                  │                  │
┌───────▼───────┐  ┌───────▼───────┐  ┌───────▼───────┐
│  SQL Server   │  │ Apache Kafka  │  │  Azure Services│
│  EF Core +    │  │ Event-Driven  │  │  App Services  │
│  Dapper       │  │ Messaging     │  │  Service Bus   │
└───────────────┘  └───────────────┘  └───────────────┘
```

---

## Tech Stack

| Layer | Technology |
|-------|-----------|
| **Runtime** | .NET 8, C# 12 |
| **API** | ASP.NET Core Web API |
| **Architecture** | Clean Architecture + CQRS + MediatR |
| **Database** | SQL Server + Entity Framework Core 8 + Dapper |
| **Messaging** | Apache Kafka (async event processing) |
| **Auth** | JWT Bearer + OAuth 2.0 + RBAC |
| **Cloud** | Azure App Services + Azure Service Bus |
| **Containers** | Docker + Docker Compose |
| **CI/CD** | GitHub Actions → Azure deployment |
| **Testing** | XUnit + Moq |
| **Docs** | Swagger / OpenAPI 3.0 |

---

## Key Features

- **Claims Submission & Adjudication** — full lifecycle from submission to payment
- **Kafka Event Streaming** — async processing decouples claim submission from adjudication
- **CQRS Pattern** — Commands and Queries separated via MediatR
- **Clean Architecture** — Domain / Application / Infrastructure / API layers
- **JWT Secured APIs** — role-based access (Admin, Reviewer, Member)
- **EF Core + Dapper** — ORM for writes, Dapper for complex read queries
- **Docker Ready** — full docker-compose with SQL Server + Kafka + Kafka UI
- **CI/CD Pipeline** — GitHub Actions → Docker Hub → Azure Web App

---

## Project Structure

```
HealthClaim360/
├── src/
│   ├── HealthClaim360.API/              # ASP.NET Core Web API
│   │   ├── Controllers/                 # ClaimsController
│   │   ├── Middleware/                  # Error handling
│   │   ├── Program.cs                   # DI + middleware pipeline
│   │   └── Dockerfile
│   ├── HealthClaim360.Domain/           # Core business entities
│   │   ├── Entities/Claim.cs
│   │   ├── Enums/ClaimStatus.cs
│   │   └── Interfaces/                  # Repository contracts
│   ├── HealthClaim360.Application/      # Business logic
│   │   ├── Claims/Commands/             # SubmitClaim, UpdateStatus
│   │   ├── Claims/Queries/              # GetById, GetAll, GetByMember
│   │   ├── Claims/Handlers/             # MediatR handlers
│   │   └── Common/Dtos.cs              # DTOs + ApiResponse
│   └── HealthClaim360.Infrastructure/   # Data access + Kafka
│       ├── Persistence/ClaimDbContext.cs
│       ├── Repositories/ClaimRepository.cs
│       └── Kafka/KafkaProducer.cs
├── tests/
│   └── HealthClaim360.UnitTests/        # XUnit + Moq tests
├── .github/workflows/azure-deploy.yml   # CI/CD pipeline
├── docker-compose.yml
└── README.md
```

---

## Getting Started

### Prerequisites
- .NET 8 SDK
- Docker Desktop
- SQL Server (or use Docker)

### Run with Docker (recommended)

```bash
# Clone the repo
git clone https://github.com/saikrishna-soma/HealthClaim360.git
cd HealthClaim360

# Start all services (API + SQL Server + Kafka + Kafka UI)
docker-compose up -d

# API runs at: http://localhost:5001
# Swagger UI:  http://localhost:5001/swagger
# Kafka UI:    http://localhost:8080
```

### Run locally

```bash
# Restore dependencies
dotnet restore HealthClaim360.sln

# Update connection string in appsettings.json
# Then run
cd src/HealthClaim360.API
dotnet run

# Run tests
dotnet test tests/HealthClaim360.UnitTests
```

---

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/v1/claims | Get all claims |
| GET | /api/v1/claims/{id} | Get claim by ID |
| GET | /api/v1/claims/member/{memberId} | Get claims by member |
| GET | /api/v1/claims/number/{claimNumber} | Get by claim number |
| POST | /api/v1/claims | Submit new claim |
| PATCH | /api/v1/claims/{id}/status | Update claim status |
| DELETE | /api/v1/claims/{id} | Delete claim (Admin only) |

---

## Kafka Event Flow

```
Claim Submitted
      │
      ▼
[claims-submitted topic]
      │
      ▼
Claims Adjudication Service (consumer)
      │
      ▼
[claims-status-updated topic]
      │
      ▼
Notification Service (consumer)
```

---

## CI/CD Pipeline

```
Push to main
     │
     ▼
Build & Test (GitHub Actions)
     │
     ▼
Docker Build & Push to Docker Hub
     │
     ▼
Deploy to Azure Web App
```

---

## Author

**Sai Krishna Soma** — Senior Full Stack .NET Developer  
10+ years building enterprise systems in Healthcare, FinTech, and Government  
📧 krishna5913575@gmail.com  
🔗 [LinkedIn](https://linkedin.com/in/saikrishna-soma)

---

## License

MIT License — free to use for learning and reference.
