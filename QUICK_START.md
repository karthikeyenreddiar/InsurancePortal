# Quick Start Guide - Insurance Portal

## 🚀 Start the Application

### Easiest Way - Use the PowerShell Script
```powershell
.\start-all-services.ps1
```

This will open 5 PowerShell windows, one for each service.

## 🌐 Access the Application

Once all services are running (wait about 30 seconds):

1. **Open your browser** and go to: **http://localhost:5000**
2. You'll see the Insurance Portal home page
3. Navigate using the menu on the left

## 📱 Available Pages

- **Home** - Welcome page with quick links
- **Dashboard** - Overview of customers, policies, and claims
- **Customers** - Manage customer records
- **Policies** - Manage insurance policies
- **Claims** - Submit and track claims

## 🧪 Test the Application

### Pre-loaded Sample Data

The application comes with sample data:

**Customers:**
- John Doe (john.doe@example.com)
- Jane Smith (jane.smith@example.com)

**Policies:**
- POL-001 (Auto insurance for John)
- POL-002 (Home insurance for John)
- POL-003 (Health insurance for Jane)

**Claims:**
- CLM-001 (Fender bender claim)

### Try These Actions

1. **View Dashboard**
   - Click "Dashboard" in the menu
   - See summary cards and recent data

2. **Add a New Customer**
   - Go to "Customers"
   - Click "Add New Customer"
   - Fill in the form and click "Save"

3. **Create a Policy**
   - Go to "Policies"
   - Click "Add New Policy"
   - Select a policy type (Auto, Home, Health, Life)
   - Fill in details and save

4. **Submit a Claim**
   - Go to "Claims"
   - Click "Submit New Claim"
   - Enter claim details
   - Select a status

## 🔍 API Documentation

Each microservice has Swagger documentation:

- **Customer Service**: http://localhost:5026/swagger
- **Policy Service**: http://localhost:5004/swagger
- **Claims Service**: http://localhost:5097/swagger

You can test the APIs directly from Swagger UI.

## ⚠️ Important Notes

1. **All data is in-memory** - Data will be lost when you stop the services
2. **Run all 5 services** - The application needs all services running
3. **Wait for startup** - Give services 20-30 seconds to fully start
4. **Port conflicts** - If ports are in use, you'll need to change them in launchSettings.json

## 🛑 Stop the Application

To stop all services:
- Close each PowerShell window
- Or press `Ctrl+C` in each terminal

## 📊 Service Ports

| Service | Port | URL |
|---------|------|-----|
| Frontend | 5000 | http://localhost:5000 |
| API Gateway | 5220 | http://localhost:5220 |
| Customer Service | 5026 | http://localhost:5026 |
| Policy Service | 5004 | http://localhost:5004 |
| Claims Service | 5097 | http://localhost:5097 |

## 🐛 Troubleshooting

**Problem: "Connection refused" or "Cannot connect to API"**
- Solution: Make sure all 5 services are running

**Problem: "Port already in use"**
- Solution: Stop any other applications using these ports, or modify the ports in Properties/launchSettings.json

**Problem: "Build failed"**
- Solution: Run `dotnet restore` and then `dotnet build` from the root directory

**Problem: "Data not showing in UI"**
- Solution: Check browser console (F12) for errors. Ensure API Gateway is running.

## 💡 Tips

- Use browser DevTools (F12) to see API calls
- Check the PowerShell windows for service logs
- Swagger UI is great for testing APIs directly
- The application uses Bootstrap, so it's mobile-responsive

## 📚 More Information

See `README.md` for detailed documentation and `IMPLEMENTATION_SUMMARY.md` for technical details.

---

**Enjoy exploring the Insurance Portal! 🎉**
