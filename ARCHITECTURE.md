# Insurance Portal - Architecture Diagram

## System Architecture

```
┌─────────────────────────────────────────────────────────────────────┐
│                         USER BROWSER                                 │
│                                                                      │
│  ┌────────────────────────────────────────────────────────────┐    │
│  │         Blazor WebAssembly Application                      │    │
│  │              (InsurancePortal.Web)                          │    │
│  │                                                              │    │
│  │  Pages:                                                      │    │
│  │  • Home (/)                                                  │    │
│  │  • Dashboard (/dashboard)                                    │    │
│  │  • Customers (/customers)                                    │    │
│  │  • Policies (/policies)                                      │    │
│  │  • Claims (/claims)                                          │    │
│  │                                                              │    │
│  │  Services:                                                   │    │
│  │  • ApiService (HTTP Client)                                  │    │
│  └────────────────────────────────────────────────────────────┘    │
│                              ↓                                       │
│                         HTTP Requests                                │
└──────────────────────────────┬──────────────────────────────────────┘
                               ↓
┌──────────────────────────────────────────────────────────────────────┐
│                         API GATEWAY                                   │
│                      (Ocelot - Port 5220)                            │
│                                                                       │
│  Routes:                                                              │
│  • /customers/*    → CustomerService:5026                            │
│  • /policies/*     → PolicyService:5004                              │
│  • /claims/*       → ClaimsService:5097                              │
└──────────────────────────────────────────────────────────────────────┘
                               ↓
                    ┌──────────┴──────────┐
                    ↓          ↓          ↓
┌──────────────────────┐  ┌──────────────────────┐  ┌──────────────────────┐
│  CustomerService     │  │   PolicyService      │  │   ClaimsService      │
│    (Port 5026)       │  │    (Port 5004)       │  │    (Port 5097)       │
│                      │  │                      │  │                      │
│  Controllers:        │  │  Controllers:        │  │  Controllers:        │
│  • CustomerController│  │  • PolicyController  │  │  • ClaimsController  │
│                      │  │                      │  │                      │
│  Models:             │  │  Models:             │  │  Models:             │
│  • Customer          │  │  • Policy            │  │  • Claim             │
│                      │  │                      │  │                      │
│  Endpoints:          │  │  Endpoints:          │  │  Endpoints:          │
│  • GET /api/customer │  │  • GET /api/policy   │  │  • GET /api/claims   │
│  • POST              │  │  • POST              │  │  • POST              │
│  • PUT               │  │  • PUT               │  │  • PUT               │
│  • DELETE            │  │  • DELETE            │  │  • DELETE            │
│                      │  │  • GET by customer   │  │  • GET by policy     │
│                      │  │                      │  │                      │
│  Data Storage:       │  │  Data Storage:       │  │  Data Storage:       │
│  • In-Memory List    │  │  • In-Memory List    │  │  • In-Memory List    │
│                      │  │                      │  │                      │
│  Swagger: ✓          │  │  Swagger: ✓          │  │  Swagger: ✓          │
└──────────────────────┘  └──────────────────────┘  └──────────────────────┘
```

## Data Flow Example: Creating a New Customer

```
1. User fills form in Customers page
   ↓
2. Blazor component calls ApiService.CreateCustomerAsync()
   ↓
3. ApiService sends POST to http://localhost:5220/customers
   ↓
4. API Gateway (Ocelot) receives request
   ↓
5. Gateway routes to http://localhost:5026/api/customer
   ↓
6. CustomerController.Post() processes request
   ↓
7. Customer added to in-memory list
   ↓
8. Response sent back through gateway
   ↓
9. Blazor UI updates with new customer
```

## Technology Stack

```
┌─────────────────────────────────────────────────────────────┐
│                      FRONTEND                                │
│  • Blazor WebAssembly (.NET 7)                              │
│  • Bootstrap 5 (UI Framework)                               │
│  • Open Iconic (Icons)                                      │
│  • HttpClient (API Communication)                           │
└─────────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────────┐
│                    API GATEWAY                               │
│  • Ocelot 20.0.0                                            │
│  • ASP.NET Core (.NET 7)                                    │
│  • JSON Configuration                                       │
└─────────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────────┐
│                   MICROSERVICES                              │
│  • ASP.NET Core Web API (.NET 7)                            │
│  • Swagger/OpenAPI                                          │
│  • In-Memory Data Storage                                   │
│  • RESTful Architecture                                     │
└─────────────────────────────────────────────────────────────┘
```

## Deployment Architecture (Future - Azure)

```
┌────────────────────────────────────────────────────────────────┐
│                        AZURE CLOUD                              │
│                                                                 │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │  Azure Static Web Apps / Azure App Service              │  │
│  │  (Blazor WebAssembly Frontend)                           │  │
│  └──────────────────────────────────────────────────────────┘  │
│                            ↓                                    │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │  Azure Application Gateway / API Management              │  │
│  │  (API Gateway with Ocelot)                               │  │
│  └──────────────────────────────────────────────────────────┘  │
│                            ↓                                    │
│         ┌──────────────────┴──────────────────┐                │
│         ↓                  ↓                  ↓                │
│  ┌─────────────┐    ┌─────────────┐    ┌─────────────┐        │
│  │ App Service │    │ App Service │    │ App Service │        │
│  │  Customer   │    │   Policy    │    │   Claims    │        │
│  │  Service    │    │   Service   │    │   Service   │        │
│  └─────────────┘    └─────────────┘    └─────────────┘        │
│         ↓                  ↓                  ↓                │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │              Azure SQL Database                          │  │
│  │  (Replaces In-Memory Storage)                            │  │
│  └──────────────────────────────────────────────────────────┘  │
│                                                                 │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │         Azure Application Insights                       │  │
│  │  (Monitoring, Logging, Telemetry)                        │  │
│  └──────────────────────────────────────────────────────────┘  │
│                                                                 │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │         Azure Key Vault                                  │  │
│  │  (Secrets, Connection Strings)                           │  │
│  └──────────────────────────────────────────────────────────┘  │
└────────────────────────────────────────────────────────────────┘
```

## Communication Patterns

### Synchronous Communication (Current)
```
Frontend → API Gateway → Microservice → Response
```

### Future Enhancements - Asynchronous Communication
```
Microservice → Azure Service Bus → Event Handler → Database
```

## Security Layers (Future)

```
┌─────────────────────────────────────────────────────────────┐
│  1. Azure AD B2C / Identity Server                          │
│     • User Authentication                                   │
│     • JWT Token Generation                                  │
└─────────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────────┐
│  2. API Gateway                                             │
│     • Token Validation                                      │
│     • Rate Limiting                                         │
│     • CORS Policies                                         │
└─────────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────────┐
│  3. Microservices                                           │
│     • Authorization Policies                                │
│     • Role-Based Access Control                             │
│     • Data Validation                                       │
└─────────────────────────────────────────────────────────────┘
```

## Current Implementation Status

✅ **Implemented:**
- Blazor WebAssembly Frontend
- API Gateway with Ocelot
- Three Microservices (Customer, Policy, Claims)
- In-Memory Data Storage
- Swagger Documentation
- RESTful APIs

⏳ **Not Yet Implemented:**
- Database Persistence
- Authentication/Authorization
- Azure Deployment
- Application Insights
- Health Checks
- Distributed Caching
- Message Queue
- Unit/Integration Tests

## Scalability Considerations

```
Current Setup (Single Instance):
Frontend (1) → Gateway (1) → Services (3)

Future Scaled Setup:
                    ┌→ Gateway (1) → Services (3)
Load Balancer → ┌→ Gateway (2) → Services (3)
                    └→ Gateway (3) → Services (3)

With Auto-scaling in Azure:
- Each service can scale independently
- Load balancer distributes traffic
- Database handles concurrent connections
```
