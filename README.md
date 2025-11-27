# Insurance Customer Portal

A microservices-based Insurance Customer Portal built with .NET 7, featuring a Blazor WebAssembly frontend and RESTful API services.

## Architecture

This solution follows a microservices architecture with the following components:

### Backend Services
- **CustomerService** (Port 5026) - Manages customer information
- **PolicyService** (Port 5004) - Manages insurance policies
- **ClaimsService** (Port 5097) - Manages insurance claims
- **ApiGateway** (Port 5220) - Ocelot API Gateway for routing requests

### Frontend
- **InsurancePortal.Web** - Blazor WebAssembly application

## Features

✅ **Customer Management**
- Create, read, update, and delete customer records
- View customer details including contact information

✅ **Policy Management**
- Manage insurance policies (Auto, Home, Health, Life)
- Link policies to customers
- Track policy dates and amounts

✅ **Claims Management**
- Submit new insurance claims
- Track claim status (Submitted, Under Review, Approved, Rejected, Paid)
- View claims by policy

✅ **Dashboard**
- Overview of total customers, active policies, and claims
- Recent customers and claims display

## Technology Stack

- **.NET 7** - Backend services and frontend
- **Blazor WebAssembly** - Frontend framework
- **Ocelot** - API Gateway
- **ASP.NET Core Web API** - RESTful services
- **Bootstrap 5** - UI styling
- **Open Iconic** - Icons

## Getting Started

### Prerequisites
- .NET 7 SDK or later
- Visual Studio 2022 or VS Code (optional)

### Running the Application

You need to run all services simultaneously. Open **4 separate terminal windows**:

#### Terminal 1 - Customer Service
```powershell
cd src/CustomerService
dotnet run
```

#### Terminal 2 - Policy Service
```powershell
cd src/PolicyService
dotnet run
```

#### Terminal 3 - Claims Service
```powershell
cd src/ClaimsService
dotnet run
```

#### Terminal 4 - API Gateway
```powershell
cd src/ApiGateway
dotnet run
```

#### Terminal 5 - Blazor Frontend
```powershell
cd src/InsurancePortal.Web
dotnet run
```

### Accessing the Application

Once all services are running:

- **Frontend Application**: http://localhost:5000 (or the port shown in the terminal)
- **API Gateway**: http://localhost:5220
- **Customer Service Swagger**: http://localhost:5026/swagger
- **Policy Service Swagger**: http://localhost:5004/swagger
- **Claims Service Swagger**: http://localhost:5097/swagger

## Project Structure

```
InsurancePortal/
├── src/
│   ├── ApiGateway/              # Ocelot API Gateway
│   │   ├── ocelot.json          # Gateway routing configuration
│   │   └── Program.cs
│   ├── CustomerService/         # Customer microservice
│   │   ├── Controllers/
│   │   ├── Models/
│   │   └── Program.cs
│   ├── PolicyService/           # Policy microservice
│   │   ├── Controllers/
│   │   ├── Models/
│   │   └── Program.cs
│   ├── ClaimsService/           # Claims microservice
│   │   ├── Controllers/
│   │   ├── Models/
│   │   └── Program.cs
│   └── InsurancePortal.Web/     # Blazor WebAssembly frontend
│       ├── Pages/               # Razor pages
│       ├── Services/            # API service clients
│       ├── Models/              # Data models
│       └── Shared/              # Shared components
├── InsurancePortal.sln
└── implementation_plan.md
```

## API Endpoints

### Via API Gateway (http://localhost:5220)

#### Customers
- `GET /customers` - Get all customers
- `GET /customers/{id}` - Get customer by ID
- `POST /customers` - Create new customer
- `PUT /customers/{id}` - Update customer
- `DELETE /customers/{id}` - Delete customer

#### Policies
- `GET /policies` - Get all policies
- `GET /policies/{id}` - Get policy by ID
- `GET /policies/customer/{customerId}` - Get policies by customer
- `POST /policies` - Create new policy
- `PUT /policies/{id}` - Update policy
- `DELETE /policies/{id}` - Delete policy

#### Claims
- `GET /claims` - Get all claims
- `GET /claims/{id}` - Get claim by ID
- `GET /claims/policy/{policyId}` - Get claims by policy
- `POST /claims` - Create new claim
- `PUT /claims/{id}` - Update claim
- `DELETE /claims/{id}` - Delete claim

## Data Storage

Currently, all services use **in-memory data storage** for demonstration purposes. Data will be lost when services restart.

## Future Enhancements

- [ ] Add database persistence (SQL Server/Azure SQL)
- [ ] Implement authentication and authorization
- [ ] Add Application Insights for monitoring
- [ ] Add health checks
- [ ] Deploy to Azure (App Services, Container Apps, or AKS)
- [ ] Add unit and integration tests
- [ ] Implement CORS policies
- [ ] Add API versioning
- [ ] Implement caching (Redis)
- [ ] Add message queue for async operations (Azure Service Bus)

## Development Notes

- All services are configured with Swagger for API documentation
- CORS is enabled for local development
- The API Gateway routes all frontend requests to appropriate microservices
- Bootstrap 5 is used for responsive UI design

## License

This is a demonstration project for educational purposes.
