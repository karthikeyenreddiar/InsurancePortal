using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using InsurancePortal.Web;
using InsurancePortal.Web.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// ============================================
// API SERVICE CONFIGURATION
// ============================================
// Set USE_MOCK_API to true to use mock data (no backend services needed)
// Set USE_MOCK_API to false to use real API (requires all microservices running)
const bool USE_MOCK_API = true;

if (USE_MOCK_API)
{
    Console.WriteLine("🔧 Using MOCK API - No backend services required");
    builder.Services.AddScoped<IApiService, MockApiService>();
}
else
{
    Console.WriteLine("🌐 Using REAL API - Ensure all backend services are running");
    builder.Services.AddScoped<IApiService, ApiService>();
}
// ============================================

await builder.Build().RunAsync();
