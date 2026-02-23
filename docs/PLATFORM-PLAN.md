# Pet Shelter Platform (Portfolio) - Bounded Contexts, Integrations, and Tech Stack

> **Reference document — reviewed Feb 2025**  
> This is the original architectural plan. It may need refinement as the project evolves.

---

## Goals
- Demonstrate senior software architecture with DDD bounded contexts and event-driven microservices
- Primary stack: .NET 10 / C# 14 on Azure
- One bounded context in Python (Django): Donations
- One bounded context on AWS to learn multi-cloud: PetShop
- Reporting with Elasticsearch
- Infrastructure as Code with Terraform
- Devcontainers per bounded context for reproducible local development

---

## High-Level Integration Model

### Core principles
- Each bounded context owns its data and its schema
- Cross-context communication happens through domain events (asynchronous) and minimal synchronous reads only when needed
- Shared identities are referenced by IDs (AnimalId, PersonId), not by shared databases

### Event backbone
- Primary event bus: **Azure Service Bus** Topics
- AWS side uses SNS/SQS and forwards selected events to Azure Service Bus via a bridge consumer

---

## Bounded Contexts Overview and Connections

### 1) PetsRegistry
**Purpose**
- Global identity and lifecycle baseline for animals

**Owns**
- Animal identity data (basic profile)
- Animal status (Shelter, Adopted, External/Owned, Deceased)
- Links to current owner (PersonId) when applicable

**Tech**
- Backend: .NET 10 / C# 14
- Cloud: Azure
- Messaging: Azure Service Bus
- Database: MongoDB Atlas (free tier) — see learning notes for SQL vs NoSQL rationale
- Dev: devcontainer dedicated to this context

**Publishes events**
- AnimalRegistered
- AnimalInfoUpdated
- AnimalStatusChanged
- AnimalOwnerChanged

**Consumes events**
- AdoptionCompleted (from ShelterAdoption) to update owner/status
- PersonUpdated or PersonMerged (from Identity) if you implement identity changes

**Connects to**
- ShelterAdoption (consumer of animal events)
- Veterinary (consumer of animal events)
- Donations (optional, if donations can be linked to animals)
- Reporting (consumer of all events)
- Financial (consumer of money-related events only; may still reference AnimalId)

---

### 2) ShelterAdoption
**Purpose**
- Shelter intake and adoption workflow for shelter animals

**Owns**
- Shelter-specific animal data (behavior notes, suitability, internal status)
- Adoption requests, screening steps, approvals, contracts

**Tech**
- Backend: .NET 10 / C# 14
- Cloud: Azure
- Messaging: Azure Service Bus
- Database: PostgreSQL
- Frontend: future (Angular or React inside this context)
- Dev: devcontainer dedicated to this context

**Publishes events**
- ShelterEntryRecorded
- AdoptionRequested
- AdoptionApproved
- AdoptionCompleted
- AdoptionFeePaid (financial event)

**Consumes events**
- AnimalRegistered, AnimalInfoUpdated, AnimalStatusChanged (from PetsRegistry)
- PersonRegistered, PersonUpdated (from Identity)

**Connects to**
- PetsRegistry (reads animal identity via events and references AnimalId)
- Identity (references PersonId)
- Financial (AdoptionFeePaid)
- Reporting (all adoption lifecycle events)

---

### 3) Identity
**Purpose**
- Global identity for people in the platform

**Owns**
- Person (adopters, donors, owners, internal staff)
- Authentication and authorization (later integration with Azure AD B2C if desired)

**Tech**
- Backend: .NET 10 / C# 14
- Cloud: Azure
- Messaging: Azure Service Bus
- Database: PostgreSQL or Azure SQL (choose one and be consistent, PostgreSQL is simpler)
- Dev: devcontainer dedicated to this context

**Publishes events**
- PersonRegistered
- PersonUpdated
- PersonDeactivated (optional)

**Consumes events**
- None required initially

**Connects to**
- ShelterAdoption (adopters)
- Veterinary (owners/clients)
- Donations (donors)
- PetsRegistry (ownership references PersonId)
- Reporting (identity projections)

---

### 4) Donations (Python)
**Purpose**
- Donations and campaigns with full transparency

**Owns**
- Donation records, campaigns, donor-facing transparency endpoints
- Audit-grade traceability for inbound donation flows

**Tech**
- Backend: Python + Django + Django REST Framework
- Cloud: Azure (app service or container)
- Messaging: Azure Service Bus
- Database: PostgreSQL
- Frontend: optional (public transparency UI inside this context in the future)
- Dev: devcontainer dedicated to this context

**Publishes events**
- DonationReceived
- DonationRefunded
- DonationAllocated (optional, if you later track allocations)

**Consumes events**
- PersonRegistered, PersonUpdated (from Identity) to link donors
- AnimalRegistered (optional, if donations can be earmarked per animal)

**Connects to**
- Financial (DonationReceived, DonationRefunded)
- Reporting (public transparency projections)
- Identity (donor identity)

---

### 5) Veterinary
**Purpose**
- Medical history, vaccines, treatments, appointments

**Owns**
- MedicalRecord, VaccinationRecord, VetAppointment, Treatment
- Patient concept that references AnimalId from PetsRegistry

**Tech**
- Backend: .NET 10 / C# 14 (as planned)
- Cloud: Azure
- Messaging: Azure Service Bus
- Database: PostgreSQL
- Frontend: future (MAUI + SignalR is a great fit for real-time clinic UI)
- Dev: devcontainer dedicated to this context

**Publishes events**
- VetAppointmentCompleted
- VaccinationGiven
- VetServiceInvoiced (optional)
- VetPaymentReceived (financial event)

**Consumes events**
- AnimalRegistered, AnimalInfoUpdated, AnimalStatusChanged (from PetsRegistry)
- PersonRegistered, PersonUpdated (from Identity) for owners/clients

**Connects to**
- PetsRegistry (AnimalId reference + updates)
- Identity (PersonId reference for owners)
- Financial (VetPaymentReceived)
- Reporting (medical and vaccination projections)

---

### 6) PetShop (AWS)
**Purpose**
- Product catalog, stock, sales and orders

**Owns**
- Products, stock levels, orders/payments within PetShop domain

**Tech**
- Backend: .NET 10 / C# 14 (or Lambda runtime equivalent) on AWS
- Cloud: AWS
- Messaging: SNS/SQS internally
- Database: DynamoDB (free tier friendly and good fit for catalog/stock patterns)
- Dev: devcontainer dedicated to this context (plus AWS tooling as needed)

**Publishes events**
- ProductCreated
- ProductUpdated
- StockUpdated
- OrderPaid (financial event)
- RefundIssued (financial event)

**Consumes events**
- PersonRegistered (optional, if you want customer identity linkage)
- Possibly AnimalRegistered (optional, if products link to pet profiles later)

**Cross-cloud connection**
- AWS -> Azure bridge:
  - A small consumer forwards selected events (OrderPaid, RefundIssued, StockUpdated if needed) to Azure Service Bus

**Connects to**
- Financial (OrderPaid, RefundIssued)
- Reporting (sales analytics)
- Identity (optional)

---

### 7) Financial
**Purpose**
- Central ledger and accounting source of truth

**Owns**
- Accounts, transactions, categorizations, immutable ledger entries
- System-wide money truth for transparency and reporting

**Tech**
- Backend: .NET 10 / C# 14
- Cloud: Azure
- Messaging: Azure Service Bus
- Database: PostgreSQL
- Dev: devcontainer dedicated to this context

**Publishes events**
- LedgerEntryRecorded (optional, if Reporting wants normalized finance entries)
- AccountBalanceUpdated (optional)

**Consumes events**
- DonationReceived, DonationRefunded (from Donations)
- AdoptionFeePaid (from ShelterAdoption)
- VetPaymentReceived (from Veterinary)
- OrderPaid, RefundIssued (from PetShop via AWS->Azure bridge)

**Connects to**
- Reporting (finance projections)
- Donations, ShelterAdoption, Veterinary, PetShop (as event sources)

---

### 8) Reporting
**Purpose**
- Read models, dashboards, transparency views, search and analytics

**Owns**
- Denormalized projections only
- No core business logic, no ownership of domain truth

**Tech**
- Backend: .NET 10 / C# 14 (worker) on Azure
- Messaging: Azure Service Bus (subscribes widely)
- Storage: Elasticsearch for search/analytics, optionally PostgreSQL for structured read models
- Dev: devcontainer dedicated to this context

**Consumes events**
- All major domain events from all bounded contexts

**Produces**
- Search indexes (animals, adoptions, donations, transactions, products)
- Public transparency views (especially donations and finance)

**Connects to**
- Everything, but only as a consumer
- Frontends (future) can query Reporting for fast read scenarios

---

## Event Channels (Suggested Topics)
Azure Service Bus Topics:
- animal-events (PetsRegistry)
- identity-events (Identity)
- adoption-events (ShelterAdoption)
- veterinary-events (Veterinary)
- donation-events (Donations)
- financial-events (Financial normalized events, optional)
- petshop-events (from AWS bridge into Azure, optional separate topic)
- reporting-ingest (optional, or Reporting subscribes directly to all topics)

AWS:
- petshop-events-topic (SNS)
- petshop-orders-queue, petshop-stock-queue (SQS)
- bridge-forwarder reads from SQS and publishes into Azure Service Bus

---

## Repository Strategy
- Monorepo for portfolio clarity and easier execution by reviewers
- In enterprise, both monorepo and multi-repo can be valid:
  - Multi-repo when teams deploy independently and governance is per-service
  - Monorepo when coordination and shared standards are critical

---

## Infrastructure as Code
Terraform structure (planned):
- /infrastructure/terraform/azure
  - service-bus, postgres, app services/functions, monitoring basics
- /infrastructure/terraform/aws
  - api gateway, lambdas, dynamodb, sns/sqs

---

## Testing
- Unit tests per bounded context
- Integration tests per context (DB, Service Bus)
- Playwright E2E tests as a lightweight smoke suite:
  - Built to be AI-assisted and fast to validate main flows
  - Stored in /tests/playwright
  - Initially runs against APIs (Bruno/Postman style), later against Angular/React UIs

---

## Future AI Readiness
Planned groundwork:
- Consistent domain events with stable schemas and versioning
- Reporting indexes in Elasticsearch suitable for analytics and search
- Ability to add an AI domain later that consumes events and uses:
  - Search + summarization (animal profiles, medical summaries)
  - Recommendations (products, adoption matches)
  - Forecasting (stock, donations, shelter capacity)
