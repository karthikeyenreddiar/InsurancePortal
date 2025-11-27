# Insurance Customer Portal Implementation Plan

## Phase 1: Core Microservices Implementation
- [x] **CustomerService**
    - [x] Define Customer Model
    - [x] Implement CustomerController with CRUD operations (In-memory for prototype)
    - [x] Enable Swagger
- [x] **PolicyService**
    - [x] Define Policy Model
    - [x] Implement PolicyController with CRUD operations
- [x] **ClaimsService**
    - [x] Define Claim Model
    - [x] Implement ClaimsController with CRUD operations

## Phase 2: API Gateway
- [x] **ApiGateway**
    - [x] Install Ocelot
    - [x] Configure routing to microservices

## Phase 3: Frontend
- [x] **InsurancePortal.Web**
    - [x] Create Service Proxies/Clients
    - [x] Implement Customer Dashboard
    - [x] Implement Policy Management UI
    - [x] Implement Claims Submission UI

## Phase 4: Infrastructure & Monitoring (Azure)
- [ ] Add Health Checks
- [ ] Configure Application Insights (if credentials provided)
