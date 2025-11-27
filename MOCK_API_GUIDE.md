# Mock API Testing Guide

## Overview

The Insurance Portal now supports **Mock API mode**, which allows you to test the frontend application **without running any backend microservices**. This is perfect for:

- 🚀 **Quick frontend development**
- 🧪 **Testing UI components**
- 📱 **Demos and presentations**
- 🎓 **Learning and experimentation**

## How It Works

The application uses **Dependency Injection** with an `IApiService` interface that has two implementations:

1. **MockApiService** - In-memory data, no backend needed
2. **ApiService** - Real HTTP calls to microservices

## Switching Between Mock and Real API

### Option 1: Using Mock API (Default)

Open `src/InsurancePortal.Web/Program.cs` and set:

```csharp
const bool USE_MOCK_API = true;  // ✅ Use Mock API
```

Then run:
```powershell
cd src/InsurancePortal.Web
dotnet run
```

**That's it!** No other services needed. Open http://localhost:5000 and start testing.

### Option 2: Using Real API

Open `src/InsurancePortal.Web/Program.cs` and set:

```csharp
const bool USE_MOCK_API = false;  // ✅ Use Real API
```

Then you need to start all backend services:
```powershell
# Run from project root
.\start-all-services.ps1
```

## Mock API Features

### ✅ What Works with Mock API

- ✅ **All CRUD operations** (Create, Read, Update, Delete)
- ✅ **Data persistence** (within browser session)
- ✅ **Realistic delays** (300ms simulated network latency)
- ✅ **Pre-loaded sample data**
- ✅ **All UI features** work exactly the same

### 📊 Pre-loaded Sample Data

**Customers (2):**
- John Doe - john.doe@example.com
- Jane Smith - jane.smith@example.com

**Policies (3):**
- POL-001 - Auto insurance for John
- POL-002 - Home insurance for John
- POL-003 - Health insurance for Jane

**Claims (1):**
- CLM-001 - Fender bender claim

### ⚠️ Limitations

- ❌ Data is lost when you refresh the browser
- ❌ No real database persistence
- ❌ No cross-tab data sharing
- ❌ No real API validation

## Testing Scenarios

### Scenario 1: Test Customer Management

1. Start with Mock API mode
2. Go to Customers page
3. Add a new customer
4. Edit the customer
5. Delete the customer
6. All operations work instantly!

### Scenario 2: Test Policy Creation

1. Go to Policies page
2. Click "Add New Policy"
3. Fill in policy details
4. Select policy type (Auto, Home, Health, Life)
5. Save and see it in the list

### Scenario 3: Test Claims Workflow

1. Go to Claims page
2. Submit a new claim
3. Change claim status
4. Update claim details
5. Track claim lifecycle

### Scenario 4: Test Dashboard

1. Go to Dashboard
2. See summary cards update
3. View recent customers and claims
4. All data loads from mock API

## Quick Start Commands

### Test with Mock API (Fastest)
```powershell
# Set USE_MOCK_API = true in Program.cs
cd src/InsurancePortal.Web
dotnet run
# Open http://localhost:5000
```

### Test with Real API (Full Stack)
```powershell
# Set USE_MOCK_API = false in Program.cs
.\start-all-services.ps1
# Wait 30 seconds for all services to start
# Open http://localhost:5000
```

## Development Workflow

### Frontend Development
```
1. Set USE_MOCK_API = true
2. Run only the Blazor app
3. Make UI changes
4. Test immediately (no backend needed)
5. Iterate quickly
```

### Full Stack Testing
```
1. Set USE_MOCK_API = false
2. Start all microservices
3. Test real API integration
4. Verify end-to-end flow
5. Test with Swagger
```

## Comparison

| Feature | Mock API | Real API |
|---------|----------|----------|
| **Setup Time** | Instant | ~30 seconds |
| **Services Needed** | 1 (Frontend only) | 5 (All services) |
| **Data Persistence** | Browser session | In-memory (per service) |
| **Network Latency** | Simulated (300ms) | Real |
| **API Gateway** | Not used | Ocelot routing |
| **Swagger Testing** | Not available | Available |
| **Best For** | UI development | Integration testing |

## Console Messages

When you run the application, you'll see:

**Mock API Mode:**
```
🔧 Using MOCK API - No backend services required
```

**Real API Mode:**
```
🌐 Using REAL API - Ensure all backend services are running
```

## Troubleshooting

### Problem: Changes not persisting
**Solution:** This is expected with Mock API. Data is in-memory and lost on refresh.

### Problem: Want to test real API calls
**Solution:** Set `USE_MOCK_API = false` and start all backend services.

### Problem: Getting API errors
**Solution:** Check if you're in Real API mode. If yes, ensure all services are running.

## Advanced: Creating Custom Mock Data

You can customize the mock data by editing `MockApiService.cs`:

```csharp
public MockApiService()
{
    _customers = new List<Customer>
    {
        // Add your custom customers here
        new Customer { Id = 1, FirstName = "Custom", ... }
    };
    
    // Add custom policies and claims
}
```

## Benefits of Mock API

1. **⚡ Faster Development** - No need to start backend services
2. **🔧 Easier Testing** - Test UI without backend dependencies
3. **📱 Better Demos** - Show UI features without infrastructure
4. **🎓 Learning Friendly** - Focus on frontend without backend complexity
5. **🚀 Quick Prototyping** - Iterate on UI designs rapidly

## Production Deployment

For production, you would:
1. Set `USE_MOCK_API = false`
2. Deploy all microservices to Azure
3. Update API Gateway URL in `ApiService.cs`
4. Use real database instead of in-memory storage

## Summary

The Mock API feature gives you the **best of both worlds**:
- Use **Mock API** for fast frontend development
- Use **Real API** for integration testing

Simply toggle the `USE_MOCK_API` flag in `Program.cs` to switch modes!

---

**Happy Testing! 🎉**
