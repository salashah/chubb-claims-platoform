# AI Working Journal

## Chubb APAC Claims Management Platform

This journal records how AI assistance was used during development, including suggestions accepted, decisions made, challenges encountered and changes tested.

### 1. Architecture and project setup

**AI suggestion:**
Use Clean Architecture with separate Domain, Application, Infrastructure and API projects.

**Decision:** Accepted.

**Reasoning:**
This structure separates business rules from database and API implementation. It also makes the application easier to maintain and extend.

### 2. Database selection

**AI suggestion:**
Use PostgreSQL with Docker Compose for local development.

**Decision:** Accepted.

**Reasoning:**
PostgreSQL provides relational data storage, while Docker Compose makes the database easier to start consistently on different development machines.

### 3. Entity Framework Core

**AI suggestion:**
Use Entity Framework Core with PostgreSQL and database migrations.

**Decision:** Accepted.

**Implementation:**
Created the database context, repository implementations and initial migration. Verified the database tables and tested claim creation and retrieval.

### 4. Claim lifecycle and business rules

**AI suggestion:**
Represent claim statuses using an enum and maintain a history of status changes.

**Decision:** Accepted.

**Reasoning:**
A status history provides an audit trail showing previous status, new status, actor, notes and timestamp.

Implemented claim submission, assignment, approval and rejection workflows.

### 5. REST API and Kafka decisions

**AI suggestion:**
Use REST/HTTP for synchronous user operations and Kafka for asynchronous business events.

**Decision:** Accepted as the architectural direction.

**Reasoning:**
REST provides immediate responses for claim operations. Kafka will support communication with downstream services such as notifications and analytics.

### 6. Database update issue

**Challenge:**
Encountered an Entity Framework Core concurrency exception when updating claims with new status history records.

**AI investigation and suggestion:**
Review entity tracking and configure manually generated history identifiers correctly.

**Decision:** Accepted after testing.

**Implementation:**
Configured the history entity identifier with `ValueGeneratedNever()` and retained the tracked-entity update approach in the repository.

**Result:** Claim assignment, approval and rejection endpoints worked successfully.

### 7. API testing

**AI suggestion:**
Test the API endpoints independently before implementing the frontend.

**Decision:** Accepted.

**Verification:**

- Submitted a new claim.
- Retrieved all claims.
- Retrieved a claim by ID.
- Assigned a claim to an officer.
- Approved a claim.
- Rejected a claim.
- Verified claim status history.

**Result:** The tested API workflows returned the expected responses.

### 8. Security and Git preparation

**AI suggestion:**
Exclude local credentials and development-only configuration from Git.

**Decision:** Accepted.

**Implementation:**

- Created `.gitignore`.
- Excluded `.env`.
- Excluded `appsettings.Development.json`.
- Moved the API connection string into .NET User Secrets.
- Prepared `.env.example` for local setup documentation.

### 9. Next development activities

- Build the Angular claimant portal.
- Build the claims officer dashboard.
- Connect Angular to the REST API.
- Implement Kafka event publishing and consumption.
- Add architecture and setup documentation.
- Perform end-to-end testing.

### 10. Developer reflection

AI was used as a development assistant for architecture discussions, implementation guidance, debugging and documentation.

Suggestions were reviewed and tested before being accepted. Implementation decisions were based on the project requirements, simplicity, maintainability and available development time.

## Additional Development Journal – Angular and Kafka Integration

### 1. Angular Frontend

AI assistance was used to implement and troubleshoot the Angular frontend.

Implemented:

- Dashboard with claim statistics.
- Claims listing and filtering.
- Claim submission form.
- Claim details page.
- Status history display.
- Claims officer actions.

A routing issue occurred when using routerLink in the claims list. This was resolved by importing RouterLink into the standalone ClaimsList component.

### 2. Claims Officer Workflow

AI assistance helped connect the Angular interface to existing backend endpoints.

Implemented actions:

- Assign claims to officers.
- Approve claims with an approved amount and notes.
- Reject claims with a reason.

The workflow was tested through the Angular interface and existing REST APIs.

A demonstration officer ID is currently used. Authentication and role-based authorization remain future improvements.

### 3. Kafka Integration

AI assistance was used to introduce event-driven messaging while preserving Clean Architecture boundaries.

Implementation decisions:

- Apache Kafka deployed using Docker Compose.
- KRaft mode selected to avoid requiring ZooKeeper.
- Confluent.Kafka added to Claims.Infrastructure.
- IClaimEventPublisher defined in Claims.Application.
- ClaimEventPublisher implemented in Claims.Infrastructure.
- Dependency injection configured in Claims.Api.
- Kafka topic: claims.events.

### 4. Domain Events Published

The following events were implemented:

- ClaimSubmitted
- ClaimApproved
- ClaimRejected

Each event contains the event type, claim ID, UTC timestamp and relevant claim data.

### 5. Verification

The solution built successfully after the Kafka integration changes.

Kafka console consumer testing confirmed receipt of:

- ClaimSubmitted
- ClaimApproved

The ClaimRejected publisher was implemented and compiled successfully. Its end-to-end Kafka delivery still requires verification.

### 6. Architecture Trade-offs

REST was retained for synchronous user operations.

Kafka was introduced for asynchronous event distribution.

The current implementation publishes events after database persistence. This leaves a potential consistency gap if Kafka is unavailable.

The Transactional Outbox Pattern was identified as a production improvement.

### 7. AI Usage Reflection

AI assistance was used for:

- Explaining unfamiliar concepts.
- Generating implementation suggestions.
- Troubleshooting compilation and integration issues.
- Reviewing architecture decisions.
- Creating step-by-step testing instructions.

All generated changes were reviewed, integrated and tested locally.

The developer remains responsible for understanding and validating the implementation.
