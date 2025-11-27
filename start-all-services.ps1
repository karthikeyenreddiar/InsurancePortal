# Insurance Portal - Start All Services
# This script starts all microservices and the frontend in separate PowerShell windows

Write-Host "Starting Insurance Portal Services..." -ForegroundColor Green

# Start Customer Service
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\src\CustomerService'; Write-Host 'Starting Customer Service...' -ForegroundColor Cyan; dotnet run"

# Wait a bit before starting next service
Start-Sleep -Seconds 2

# Start Policy Service
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\src\PolicyService'; Write-Host 'Starting Policy Service...' -ForegroundColor Cyan; dotnet run"

# Wait a bit before starting next service
Start-Sleep -Seconds 2

# Start Claims Service
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\src\ClaimsService'; Write-Host 'Starting Claims Service...' -ForegroundColor Cyan; dotnet run"

# Wait a bit before starting next service
Start-Sleep -Seconds 2

# Start API Gateway
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\src\ApiGateway'; Write-Host 'Starting API Gateway...' -ForegroundColor Cyan; dotnet run"

# Wait for services to initialize
Start-Sleep -Seconds 5

# Start Blazor Frontend
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\src\InsurancePortal.Web'; Write-Host 'Starting Blazor Frontend...' -ForegroundColor Cyan; dotnet run"

Write-Host ""
Write-Host "All services are starting..." -ForegroundColor Green
Write-Host ""
Write-Host "Services will be available at:" -ForegroundColor Yellow
Write-Host "  - Frontend: http://localhost:5000" -ForegroundColor White
Write-Host "  - API Gateway: http://localhost:5220" -ForegroundColor White
Write-Host "  - Customer Service: http://localhost:5026/swagger" -ForegroundColor White
Write-Host "  - Policy Service: http://localhost:5004/swagger" -ForegroundColor White
Write-Host "  - Claims Service: http://localhost:5097/swagger" -ForegroundColor White
Write-Host ""
Write-Host "Press any key to exit this window (services will continue running)..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
