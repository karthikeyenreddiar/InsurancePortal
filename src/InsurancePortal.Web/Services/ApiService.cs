using System.Net.Http.Json;
using InsurancePortal.Web.Models;

namespace InsurancePortal.Web.Services;

public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;
    private const string ApiBaseUrl = "http://localhost:5220";

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(ApiBaseUrl);
    }

    // Customer Methods
    public async Task<List<Customer>> GetCustomersAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Customer>>("/customers") ?? new List<Customer>();
    }

    public async Task<Customer?> GetCustomerAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Customer>($"/customers/{id}");
    }

    public async Task<Customer?> CreateCustomerAsync(Customer customer)
    {
        var response = await _httpClient.PostAsJsonAsync("/customers", customer);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Customer>();
    }

    public async Task UpdateCustomerAsync(int id, Customer customer)
    {
        var response = await _httpClient.PutAsJsonAsync($"/customers/{id}", customer);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteCustomerAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"/customers/{id}");
        response.EnsureSuccessStatusCode();
    }

    // Policy Methods
    public async Task<List<Policy>> GetPoliciesAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Policy>>("/policies") ?? new List<Policy>();
    }

    public async Task<Policy?> GetPolicyAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Policy>($"/policies/{id}");
    }

    public async Task<List<Policy>> GetPoliciesByCustomerAsync(int customerId)
    {
        return await _httpClient.GetFromJsonAsync<List<Policy>>($"/policies/customer/{customerId}") ?? new List<Policy>();
    }

    public async Task<Policy?> CreatePolicyAsync(Policy policy)
    {
        var response = await _httpClient.PostAsJsonAsync("/policies", policy);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Policy>();
    }

    public async Task UpdatePolicyAsync(int id, Policy policy)
    {
        var response = await _httpClient.PutAsJsonAsync($"/policies/{id}", policy);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeletePolicyAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"/policies/{id}");
        response.EnsureSuccessStatusCode();
    }

    // Claim Methods
    public async Task<List<Claim>> GetClaimsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Claim>>("/claims") ?? new List<Claim>();
    }

    public async Task<Claim?> GetClaimAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Claim>($"/claims/{id}");
    }

    public async Task<List<Claim>> GetClaimsByPolicyAsync(int policyId)
    {
        return await _httpClient.GetFromJsonAsync<List<Claim>>($"/claims/policy/{policyId}") ?? new List<Claim>();
    }

    public async Task<Claim?> CreateClaimAsync(Claim claim)
    {
        var response = await _httpClient.PostAsJsonAsync("/claims", claim);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Claim>();
    }

    public async Task UpdateClaimAsync(int id, Claim claim)
    {
        var response = await _httpClient.PutAsJsonAsync($"/claims/{id}", claim);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteClaimAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"/claims/{id}");
        response.EnsureSuccessStatusCode();
    }
}
