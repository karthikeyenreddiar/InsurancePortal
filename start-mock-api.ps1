# Insurance Portal - Start Frontend Only (Mock API Mode)
# This script starts only the Blazor frontend with Mock API
# No backend services required!

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Insurance Portal - Mock API Mode" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "✅ Mock API is enabled" -ForegroundColor Green
Write-Host "✅ No backend services needed" -ForegroundColor Green
Write-Host "✅ All data is in-memory" -ForegroundColor Green
Write-Host ""
Write-Host "Starting Blazor Frontend..." -ForegroundColor Yellow
Write-Host ""

# Navigate to the web project
Set-Location -Path "$PSScriptRoot\src\InsurancePortal.Web"

# Start the Blazor app
dotnet run

Write-Host ""
Write-Host "Application stopped." -ForegroundColor Gray
