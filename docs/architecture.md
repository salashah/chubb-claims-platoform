# Chubb APAC Claims Management Platform

## Solution Architecture

### 1. Overview

The Chubb APAC Claims Management Platform is designed to support insurance claim submission and claims processing workflows.

The solution separates business logic, application use cases, infrastructure and API delivery using Clean Architecture principles.

The platform is being developed with:

- Frontend: Angular
- Backend: C# and ASP.NET Core Web API
- Database: PostgreSQL
- ORM: Entity Framework Core
- Messaging: Apache Kafka (planned)
- Local environment: Docker Compose
- Source control: Git and GitHub

### 2. High-Level Architecture

The planned architecture consists of the following components:

1. Angular Frontend
2. ASP.NET Core Claims API
3. Application Layer
4. Domain Layer
5. Infrastructure Layer
6. PostgreSQL Database
7. Kafka Messaging Platform

The Angular frontend communicates with the backend through REST APIs.

The backend handles business operations and stores claim information in PostgreSQL.

Kafka is planned for asynchronous communication with downstream services such as notification and analytics services.

### 3. Backend Architecture

The backend follows a four-project Clean Architecture structure.

#### 3.1 Claims.Domain

Responsible for core business entities and business rules.

Main entities:

- Claim
- Claimant
- ClaimStatusHistory

Main business concepts:

- Claim lifecycle and status management.
- Claim assignment.
- Claim approval and rejection.
- Claim status history and audit information.

The Domain layer does not depend on database or API implementation details.

#### 3.2 Claims.Application

Responsible for application use cases and coordination.

Contains:

- Commands
- Queries
- Handlers
- Data Transfer Objects (DTOs)
- Repository interfaces

Implemented use cases include:

- Submit claim.
- Retrieve all claims.
- Retrieve claim by ID.
- Assign claim to an officer.
- Approve claim.
- Reject claim.

#### 3.3 Claims.Infrastructure

Responsible for external technical implementation.

Contains:

- Entity Framework Core DbContext.
- PostgreSQL configuration.
- Repository implementations.
- Database entity mappings.
- Database migration support.

The infrastructure layer implements repository interfaces defined by the Application layer.

#### 3.4 Claims.Api

Responsible for exposing REST endpoints.

Main responsibilities:

- HTTP request handling.
- Request validation.
- Dependency injection.
- Application handler execution.
- HTTP response generation.
- Swagger API documentation.

### 4. Database Design

PostgreSQL is used as the relational database.

Main tables:

| Table                   | Purpose                        |
| ----------------------- | ------------------------------ |
| Claimants               | Stores claimant information    |
| Claims                  | Stores insurance claim details |
| ClaimStatusHistories    | Records claim status changes   |
| \_\_EFMigrationsHistory | Tracks database migrations     |

Relationships:

- One claimant can have multiple claims.
- One claim can have multiple status history records.

Entity Framework Core manages database access and schema migrations.

### 5. Claim Lifecycle

The current implemented workflow supports:

1. Claimant submits a claim.
2. Claim is created with Submitted status.
3. Claims officer assigns the claim.
4. Claim moves to UnderReview.
5. Officer approves or rejects the claim.
6. Status changes are recorded in claim history.

Additional statuses are defined for future workflow extensions:

- AwaitingInformation
- Settled

### 6. REST API Design

The current API endpoints are:

| Method | Endpoint                 | Purpose                 |
| ------ | ------------------------ | ----------------------- |
| POST   | /api/claims              | Submit a claim          |
| GET    | /api/claims              | Retrieve all claims     |
| GET    | /api/claims/{id}         | Retrieve claim details  |
| POST   | /api/claims/{id}/assign  | Assign claim to officer |
| POST   | /api/claims/{id}/approve | Approve a claim         |
| POST   | /api/claims/{id}/reject  | Reject a claim          |

Swagger is used to explore and test the API endpoints during development.

### 7. REST and Kafka Communication Strategy

REST/HTTP is selected for synchronous operations where the user requires an immediate response.

Examples:

- Claim submission.
- Claim retrieval.
- Claim assignment.
- Claim approval.
- Claim rejection.

Kafka is planned for asynchronous business event communication.

Potential events:

- ClaimSubmitted
- ClaimAssigned
- ClaimApproved
- ClaimRejected
- ClaimSettled

Downstream services can consume these events independently.

For production reliability, the Transactional Outbox Pattern should be considered to ensure database changes and event publishing remain consistent.

**Implementation status:** REST APIs are implemented. Kafka integration is planned.

### 8. Local Development Environment

Docker Compose is used to run PostgreSQL locally.

Prerequisites:

- .NET SDK compatible with the solution.
- Docker Desktop.
- PostgreSQL through Docker Compose.
- Node.js and Angular CLI (for frontend development).

Start the database:

```bash
docker compose up -d
```

Apply database migrations:

```bash
dotnet ef database update --project src/Claims.Infrastructure --startup-project src/Claims.Api
```

Run the API:

```bash
dotnet run --project src/Claims.Api
```

The API can be explored using its Swagger interface in the development environment.

### 9. Security Considerations and Current Limitations

Current development safeguards:

- Local database credentials are excluded from Git.
- .NET User Secrets are used for the local API connection string.
- Environment variables are used for Docker Compose configuration.

Current MVP limitations:

- Authentication and role-based authorization are not yet implemented.
- Officer identity is currently supplied through API requests.
- Kafka integration is planned.
- Production-grade logging, monitoring and deployment configuration remain future improvements.

### 10. Future Improvements

Potential next development activities:

- Complete Angular claimant portal.
- Implement claims officer dashboard.
- Add claimant-specific claim retrieval.
- Integrate Kafka event publishing and consumers.
- Implement authentication and role-based access control.
- Add automated unit and integration tests.
- Introduce transactional outbox processing.
- Improve observability and error handling.

### 11. Architecture Summary

The solution uses Clean Architecture to separate business rules from infrastructure concerns.

REST APIs support synchronous user interactions, while Kafka is intended for asynchronous communication between services.

PostgreSQL provides persistent relational storage, and Docker Compose simplifies local development.

The architecture is designed to support future enhancements while keeping the initial implementation straightforward and maintainable.

## 8. Frontend Application

The frontend is built using Angular with standalone components.

Implemented features:

- Claims dashboard with summary statistics.
- Claims listing with search and filtering.
- Claim submission form.
- Individual claim details page.
- Claim status history timeline.
- Claims officer workflow actions.

The Angular application communicates with the backend through REST APIs using Angular HttpClient.

Local development URL: http://localhost:4200

## 9. Event-Driven Architecture with Kafka

Apache Kafka is used for asynchronous claim event publishing.

The application uses REST APIs for synchronous operations and Kafka for distributing business events to downstream systems.

### Kafka Configuration

- Kafka version: 4.1.1
- Deployment: Docker Compose
- Kafka mode: KRaft (without ZooKeeper)
- External bootstrap server: localhost:29092
- Topic: claims.events
- Message format: JSON
- Message key: Claim ID

### Published Events

| Event          | Trigger                     |
| -------------- | --------------------------- |
| ClaimSubmitted | A new claim is submitted    |
| ClaimApproved  | An officer approves a claim |
| ClaimRejected  | An officer rejects a claim  |

Each event contains:

- Event type
- Claim ID
- UTC occurrence timestamp
- Event-specific data

### Implementation

The Application layer defines IClaimEventPublisher.

The Infrastructure layer implements this interface through ClaimEventPublisher using Confluent.Kafka.

Dependency injection registers the publisher in the API project.

This keeps Kafka implementation details outside the Application and Domain layers.

### Reliability Considerations

The current implementation publishes events after the PostgreSQL operation succeeds.

This is a basic implementation and does not guarantee atomicity between database persistence and Kafka publishing.

For production, the Transactional Outbox Pattern should be implemented to prevent lost or inconsistent events.

Consumers should also support idempotent processing.

## 10. Local Development

Start PostgreSQL and Kafka:

```powershell
docker compose up -d
```

Start the backend:

```powershell
dotnet run --project src/Claims.Api
```

Start the Angular frontend:

```powershell
cd frontend/chubb-claims-ui
npm start
```

Applications:

- Angular: http://localhost:4200
- Backend API: http://localhost:5206
- Swagger: http://localhost:5206/swagger
- Kafka external listener: localhost:29092

## 11. Future Improvements

- Implement authentication and role-based authorization.
- Add claimant-specific access and claim history.
- Implement the Transactional Outbox Pattern.
- Add Kafka consumers for downstream processing.
- Improve validation and automated test coverage.
- Add structured logging and monitoring.
- Support configurable officer assignment.
